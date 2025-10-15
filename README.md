# Calculadora de Salario El Salvador 🇸🇻

Una aplicación de consola en .NET para calcular el salario neto según las leyes laborales de El Salvador, incluyendo deducciones de ISSS, AFP e ISR.

## 📋 Características

- ✅ Cálculo de deducciones según legislación salvadoreña
- ✅ Soporte para períodos quincenal y mensual
- ✅ Cálculo de horas extras diurnas y nocturnas
- ✅ Jornadas diurnas (8 horas) y nocturnas (7 horas)
- ✅ Tablas ISR actualizadas
- ✅ Topes salariales para ISSS

## 🔧 Requisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) o superior

## 📦 Instalación

### Opción 1: Clonar desde GitHub

```bash
git clone https://github.com/danieldczreload/CalcularSalarioElSalvador.git
cd CalcularSalarioElSalvador/CalcularSalarioElSalvador
dotnet restore
```

### Opción 2: Descargar ZIP

1. Descarga el proyecto desde GitHub
2. Extrae el archivo
3. Navega al directorio `CalcularSalarioElSalvador`
4. Ejecuta `dotnet restore`

## 🚀 Uso

### Comando básico

```bash
dotnet run -- --salario [SALARIO_MENSUAL]
```

### Parámetros disponibles

| Parámetro | Descripción | Valores | Por defecto |
|-----------|-------------|---------|-------------|
| `--salario` | Salario mensual base | Número decimal | **Requerido** |
| `--otDiurna` | Horas extra diurnas | `hh:mm` o decimal | `0:00` |
| `--otNocturna` | Horas extra nocturnas | `hh:mm` o decimal | `0:00` |
| `--jornada` | Tipo de jornada | `diurna` \| `nocturna` | `diurna` |
| `--periodo` | Período de cálculo | `quincenal` \| `mensual` | `quincenal` |

## 📖 Ejemplos

### Ejemplo 1: Salario básico quincenal
```bash
dotnet run -- --salario 800
```

### Ejemplo 2: Con horas extra y período mensual
```bash
dotnet run -- --salario 1200 --otDiurna 10:30 --otNocturna 5:00 --periodo mensual
```

### Ejemplo 3: Jornada nocturna con horas extra
```bash
dotnet run -- --salario 900 --jornada nocturna --otNocturna 8:45
```

## 💡 Detalles del Cálculo

### Deducciones aplicadas:

#### ISSS (Instituto Salvadoreño del Seguro Social)
- **Tasa**: 3%
- **Tope mensual**: $1,000 (máximo $30/mes)
- **Tope quincenal**: $500 (máximo $15/quincena)

#### AFP (Administradora de Fondos de Pensiones)
- **Tasa**: 7.25%
- **Sin tope salarial**

#### ISR (Impuesto sobre la Renta)

**Tabla Mensual:**
| Rango salarial | Cuota fija | Tasa | Sobre exceso de |
|----------------|------------|------|-----------------|
| $0.00 - $472.00 | $0.00 | 0% | - |
| $472.01 - $895.24 | $17.67 | 10% | $472.00 |
| $895.25 - $2,038.10 | $60.00 | 20% | $895.24 |
| $2,038.11 en adelante | $288.57 | 30% | $2,038.10 |

**Tabla Quincenal:**
| Rango salarial | Cuota fija | Tasa | Sobre exceso de |
|----------------|------------|------|-----------------|
| $0.00 - $236.00 | $0.00 | 0% | - |
| $236.01 - $447.62 | $8.83 | 10% | $236.00 |
| $447.63 - $1,019.05 | $30.00 | 20% | $447.62 |
| $1,019.06 en adelante | $144.28 | 30% | $1,019.05 |

### Horas Extra:
- **Diurnas**: 200% del valor de la hora básica
- **Nocturnas**: 225% del valor de la hora básica (incluye recargo nocturno)

### Jornadas:
- **Diurna**: 8 horas
- **Nocturna**: 7 horas

## 🏗️ Estructura del Proyecto

```
CalcularSalarioElSalvador/
├── Program.cs              # Código principal
├── CalcularSalarioElSalvador.csproj  # Archivo de proyecto
├── README.md              # Este archivo
└── .gitignore            # Archivos a ignorar en Git
```

## 🤝 Contribuir

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## ⚖️ Consideraciones Legales

Este calculador se basa en las leyes laborales vigentes de El Salvador. Las tasas y topes pueden cambiar con el tiempo. Para uso oficial, siempre consulte con:

- Ministerio de Trabajo y Previsión Social
- Dirección General de Impuestos Internos
- Su contador o asesor legal

## 📄 Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para detalles.

## 📞 Soporte

Si encuentras algún problema o tienes sugerencias:

1. Abre un [Issue](https://github.com/danieldczreload/CalcularSalarioElSalvador/issues)
2. Proporciona detalles del problema
3. Incluye ejemplos de entrada y salida esperada

---

**Desarrollado con ❤️ para la comunidad salvadoreña**