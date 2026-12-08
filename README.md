# Simulación de Epidemias mediante Programación Paralela

## 1. Descripción del proyecto

Este proyecto consiste en desarrollar una simulación de propagación de una epidemia utilizando los principios de la programación paralela y el método de Monte Carlo.

La simulación representa una población de 1,000 × 1,000 individuos, donde cada persona puede encontrarse en uno de cuatro estados:

- **Susceptible:** persona que puede contraer la enfermedad.
- **Infectado:** persona que tiene la enfermedad y puede transmitirla.
- **Recuperado:** persona que superó la enfermedad.
- **Fallecido:** persona que murió a causa de la enfermedad.

El sistema ejecuta la simulación durante 365 días y permite comparar una implementación secuencial con otra paralela, utilizando diferentes cantidades de núcleos de procesamiento.

## 2. Objetivos

- Implementar una simulación epidemiológica mediante el método de Monte Carlo.
- Desarrollar una versión secuencial y otra paralela.
- Aplicar técnicas de división del trabajo mediante bloques y celdas fantasma (*Ghost Cells*).
- Utilizar reducciones paralelas para calcular las estadísticas de la población.
- Comparar los tiempos de ejecución utilizando 1, 2, 4 y 8 núcleos.
- Generar archivos CSV con los resultados.
- Crear una animación comparativa de la propagación de la epidemia.

## 3. Tecnologías utilizadas

- **C#:** lenguaje de programación principal.
- **.NET 9:** plataforma de desarrollo.
- **Visual Studio 2022:** entorno de desarrollo.
- **Parallel.For:** ejecución de tareas en paralelo.
- **Interlocked:** acumulación segura de resultados compartidos.
- **Python 3:** generación de la animación.
- **Pillow:** procesamiento de imágenes y creación del GIF.
- **Git y GitHub:** control de versiones y almacenamiento del proyecto.

## 4. Estructura del proyecto

```text
SimulacionEpidemias/
│
├── Modelos/
│   ├── EstadoPersona.cs
│   └── EstadisticaDia.cs
│
├── Servicios/
│   ├── SimulacionSIR.cs
│   ├── ExportadorCSV.cs
│   ├── ExportadorEstados.cs
│   └── GeneradorCapturas.cs
│
├── Paralelo/
│   └── SimulacionSIRParalela.cs
│
├── Capturas/
│   ├── Secuencial/
│   └── Paralela/
│
├── Resultados/
│   ├── grafica_speedup_simulacion.png
│   ├── epidemia_comparativa.gif
│   ├── estadisticas_secuencial.csv
│   ├── estadisticas_paralelo.csv
│   └── benchmark_promedios.csv
│
├── Program.cs
├── GenerarAnimacion.py
└── SimulacionEpidemias.csproj
```

## 5. Funcionamiento de la simulación

### Versión secuencial

La versión secuencial procesa la población de manera ordenada, recorriendo las celdas de la matriz y actualizando el estado de cada individuo según las probabilidades establecidas.

### Versión paralela

La versión paralela divide la matriz en bloques de trabajo para distribuir el procesamiento entre varios núcleos.

Se utilizan celdas fantasma (*Ghost Cells*) para permitir que cada bloque consulte los estados de sus vecinos, incluso cuando estos se encuentran en otro bloque.

También se utilizan mecanismos de sincronización y reducciones paralelas para calcular las estadísticas generales.

### Comparación de resultados

Ambas versiones utilizan la misma semilla y el mismo mecanismo determinista de generación de números pseudoaleatorios.

Al finalizar la simulación, se comparan las estadísticas diarias para comprobar que los resultados secuenciales y paralelos coincidan.

## 6. Parámetros de la simulación

| Parámetro | Valor |
|---|---:|
| Tamaño de la población | 1,000 × 1,000 |
| Total de individuos | 1,000,000 |
| Duración | 365 días |
| Probabilidad de contagio | 0.25 |
| Probabilidad de recuperación | 0.10 |
| Probabilidad de fallecimiento | 0.01 |
| Núcleos evaluados | 1, 2, 4 y 8 |
| Semilla aleatoria | 12345 |

## 7. Resultados del rendimiento

Se realizaron tres ejecuciones por configuración y se calculó el tiempo promedio para comparar el rendimiento.

| Versión | Núcleos | Tiempo promedio (s) | Speedup |
|---|---:|---:|---:|
| Secuencial | 1 | 5.5777 | 1.0000 |
| Paralela | 1 | 5.9036 | 0.9448 |
| Paralela | 2 | 3.3494 | 1.6653 |
| Paralela | 4 | 2.1088 | 2.6449 |
| Paralela | 8 | 1.3808 | 4.0395 |

Los resultados muestran una mejora progresiva del rendimiento al aumentar la cantidad de núcleos de procesamiento.

La mayor aceleración obtenida fue de **4.0395 con 8 núcleos**, en comparación con la ejecución secuencial.

## 8. Archivos generados

El proyecto genera diferentes archivos para almacenar y visualizar los resultados:

- `estadisticas_secuencial.csv`: estadísticas diarias de la versión secuencial.
- `estadisticas_paralelo.csv`: estadísticas diarias de la versión paralela.
- `benchmark_promedios.csv`: tiempos de ejecución y aceleración obtenidos durante las pruebas.
- `grafica_speedup_simulacion.png`: representación gráfica del rendimiento paralelo.
- `epidemia_comparativa.gif`: animación que permite observar la propagación de la epidemia en ambas versiones.
- Archivos `.bin`: capturas de los estados de la población utilizadas para generar la animación.

## 9. Requisitos para ejecutar el proyecto

- Visual Studio 2022.
- .NET 9 SDK.
- Python 3.
- Biblioteca Pillow para generar la animación.

Para instalar Pillow:

```bash
py -m pip install pillow
```

Para ejecutar el proyecto desde la carpeta que contiene el archivo `.csproj`:

```bash
dotnet run
```

Para generar la animación:

```bash
py GenerarAnimacion.py
```

La generación de estadísticas, las capturas y las pruebas de rendimiento se ejecutan mediante sus respectivos procedimientos dentro del proyecto.

## 10. Conclusión

El desarrollo de este proyecto permitió aplicar conceptos fundamentales de programación paralela mediante una simulación epidemiológica de gran tamaño.

La comparación entre las versiones secuencial y paralela permitió comprobar la coincidencia de los resultados y observar cómo la distribución del trabajo entre varios núcleos puede reducir considerablemente el tiempo de ejecución.

Además, la generación de estadísticas, archivos CSV y una animación comparativa permitió representar y analizar el comportamiento de la simulación.

Este proyecto demuestra la importancia de la programación paralela para resolver problemas que requieren procesar grandes cantidades de información.
