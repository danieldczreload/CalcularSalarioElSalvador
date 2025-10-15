using System;
using System.Globalization;
using System.Linq;

public static class Program
{
    // ====== Parámetros legales/editables ======
    // ISSS trabajador: 3% con tope salarial mensual $1,000 (→ máximo $30/mes).
    private const decimal ISSS_RATE = 0.03m;
    private const decimal ISSS_TOPE_MENSUAL = 1000m; // base máxima gravable para ISSS (mensual)

    // AFP trabajador: 7.25% (sin tope por defecto; si tu plan maneja tope, ajústalo).
    private const decimal AFP_RATE = 0.0725m;
    private static readonly decimal? AFP_TOPE_MENSUAL = null;

    // Tabla ISR mensual (clásica SV):
    //   ≤ 472.00                → 0
    //   472.01–895.24           → 10% exceso de 472.00 + 17.67
    //   895.25–2,038.10         → 20% exceso de 895.24 + 60.00
    //   > 2,038.10              → 30% exceso de 2,038.10 + 288.57
    private static readonly (decimal? hasta, decimal baseCalc, decimal tasa, decimal cuota)[] TABLA_ISR_MENSUAL =
    {
        (472.00m,     0.00m,     0.00m,   0.00m),
        (895.24m,   472.00m,     0.10m,  17.67m),
        (2038.10m,  895.24m,     0.20m,  60.00m),
        (null,      2038.10m,    0.30m, 288.57m),
    };

    // Tabla ISR quincenal (aprox. mitad de mensual):
    private static readonly (decimal? hasta, decimal baseCalc, decimal tasa, decimal cuota)[] TABLA_ISR_QUINCENAL =
    {
        (236.00m,     0.00m,     0.00m,   0.00m),
        (447.62m,   236.00m,     0.10m,   8.83m),
        (1019.05m,  447.62m,     0.20m,  30.00m),
        (null,      1019.05m,    0.30m, 144.28m),
    };

    private const decimal HORAS_DIURNA   = 8m;
    private const decimal HORAS_NOCTURNA = 7m;

    // Multiplicadores horas extra:
    // Diurna: 100% extra => 2.00; Nocturna: 100% + 25% nocturnidad => 2.25
    private const decimal MULT_OT_DIURNA   = 2.00m;
    private const decimal MULT_OT_NOCTURNA = 2.25m;

    public static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

        var argv = args.Select((v, i) => (v, i))
                       .ToDictionary(x => x.v.StartsWith("--") ? x.v : $"arg{x.i}", x => x.i);

        string GetArg(string name, string def = null)
        {
            if (argv.TryGetValue(name, out var idx) && idx + 1 < args.Length && !args[idx + 1].StartsWith("--"))
                return args[idx + 1];
            return def;
        }

        if (!argv.ContainsKey("--salario"))
        {
            Console.WriteLine("Uso:");
            Console.WriteLine("  dotnet run -- --salario 3700 --otDiurna 0:00 --otNocturna 13:25 --jornada diurna --periodo quincenal|mensual");
            return;
        }

        // Entradas
        var salarioMensual = ParseDecimal(GetArg("--salario"));
        var otDiurnaStr    = GetArg("--otDiurna",   "0:00");
        var otNoctStr      = GetArg("--otNocturna", "0:00");
        var jornada        = (GetArg("--jornada", "diurna") ?? "diurna").Trim().ToLowerInvariant();
        var periodo        = (GetArg("--periodo", "quincenal") ?? "quincenal").Trim().ToLowerInvariant(); // quincenal|mensual

        bool esMensual = periodo == "mensual";
        if (!esMensual && periodo != "quincenal")
        {
            Console.WriteLine("Valor de --periodo inválido. Usa: quincenal | mensual");
            return;
        }

        // ====== Cálculos ======
        decimal horasBase = jornada == "nocturna" ? HORAS_NOCTURNA : HORAS_DIURNA;

        // Hora básica siempre se calcula con salario mensual / 30 días / horasBase
        decimal horaBasica = salarioMensual / 30m / horasBase;

        decimal hOtDiurna = ParseHHMM(otDiurnaStr);
        decimal hOtNoct   = ParseHHMM(otNoctStr);

        decimal pagoOT = hOtDiurna * horaBasica * MULT_OT_DIURNA
                       + hOtNoct   * horaBasica * MULT_OT_NOCTURNA;

        decimal basePeriodo = esMensual ? salarioMensual : salarioMensual / 2m;
        decimal bruto = basePeriodo + pagoOT;

        // ISSS: tope prorrateado según período (1000/mes → 500/quincena)
        decimal isssTopePeriodo = esMensual ? ISSS_TOPE_MENSUAL : ISSS_TOPE_MENSUAL / 2m;
        decimal isss = Math.Min(bruto, isssTopePeriodo) * ISSS_RATE;

        // AFP (con o sin tope, prorrateando si aplica)
        decimal afp;
        if (AFP_TOPE_MENSUAL.HasValue)
        {
            decimal afpTopePeriodo = esMensual ? AFP_TOPE_MENSUAL.Value : AFP_TOPE_MENSUAL.Value / 2m;
            afp = Math.Min(bruto, afpTopePeriodo) * AFP_RATE;
        }
        else
        {
            afp = bruto * AFP_RATE;
        }

        decimal imponible = bruto - isss - afp;
        var tablaISR = esMensual ? TABLA_ISR_MENSUAL : TABLA_ISR_QUINCENAL;
        decimal isr = CalcularISR(imponible, tablaISR);

        decimal neto = bruto - isss - afp - isr;

        // ====== Salida ======
        Console.WriteLine($"\n=== Resumen {periodo} (SV) ===");
        PrintLine("Hora básica",            horaBasica);
        PrintLine("Base del período",       basePeriodo);
        PrintLine("Pago horas extra",       pagoOT);
        PrintLine("Bruto",                  bruto);
        PrintLine("ISSS",                  -isss);
        PrintLine("AFP",                   -afp);
        PrintLine("Base imponible ISR",     imponible);
        PrintLine("ISR",                   -isr);
        Console.WriteLine("===============================");
        PrintLine($"NETO {periodo.ToUpper()}", neto, strong:true);
        Console.WriteLine();

        // Tip: si cambian tasas/topes/tablas, ajusta las constantes arriba.
        // Las horas extra deben ser del mismo período seleccionado.
    }

    // ====== Utilidades ======
    private static decimal ParseDecimal(string s)
    {
        if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v))
            return v;
        throw new ArgumentException($"No pude leer el número: {s}");
    }

    private static decimal ParseHHMM(string s)
    {
        s = (s ?? "").Trim();
        if (string.IsNullOrEmpty(s)) return 0m;

        if (s.Contains(":"))
        {
            var parts = s.Split(':', 2);
            if (parts.Length != 2) throw new ArgumentException($"Formato hh:mm inválido: {s}");
            int h = int.Parse(parts[0]);
            int m = int.Parse(parts[1]);
            return h + (m / 60m);
        }
        // también aceptamos "2.5" horas
        return ParseDecimal(s);
    }

    private static decimal CalcularISR(decimal imponible, (decimal? hasta, decimal baseCalc, decimal tasa, decimal cuota)[] tabla)
    {
        foreach (var tramo in tabla)
        {
            var (hasta, baseCalc, tasa, cuota) = tramo;
            if (hasta is null)
                return imponible > baseCalc ? cuota + tasa * (imponible - baseCalc) : 0m;

            if (imponible <= hasta.Value)
                return imponible > baseCalc ? cuota + tasa * (imponible - baseCalc) : 0m;
        }
        return 0m;
    }

    private static void PrintLine(string label, decimal value, bool strong = false)
    {
        var v = Round2(value);
        Console.WriteLine($"{label,-22}: ${v:N2}");
    }

    private static decimal Round2(decimal x)
        => Math.Round(x, 2, MidpointRounding.AwayFromZero);
}
