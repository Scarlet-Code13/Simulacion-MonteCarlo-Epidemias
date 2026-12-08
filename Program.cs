
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using SimulacionEpidemias.Servicios;
using SimulacionEpidemias.Paralelo;

namespace SimulacionEpidemias;

internal class Program
{
    static void Main(string[] args)
    {
        GenerarEstadisticas();
        return;

        const int TamañoPoblacion = 1000;
        const int DiasSimulacion = 365;
        const int Semilla = 12345;
        const int Repeticiones = 3;

        int[] configuraciones = { 1, 2, 4, 8 };

        var resultados = new List<(
            string Version,
            int Nucleos,
            int Repeticion,
            double Tiempo,
            double Speedup,
            string TipoRegistro)>();

        Console.WriteLine(" BENCHMARK DE SIMULACION DE EPIDEMIAS");

        Console.WriteLine($"Poblacion: {TamañoPoblacion} x {TamañoPoblacion}");
        Console.WriteLine($"Personas: {TamañoPoblacion * TamañoPoblacion:N0}");
        Console.WriteLine($"Dias: {DiasSimulacion}");
        Console.WriteLine($"Repeticiones: {Repeticiones}");
        Console.WriteLine($"Procesadores logicos disponibles: {Environment.ProcessorCount}");

        // Calentamiento del programa.
        Console.WriteLine("\nPreparando mediciones...");

        var pruebaSecuencial = new SimulacionSIR(100, Semilla);
        var pruebaParalela = new SimulacionSIRParalela(100, Semilla);

        for (int i = 0; i < 3; i++)
        {
            pruebaSecuencial.SimularDia();
            pruebaParalela.SimularDia(2);
        }

        // Mediciones secuenciales.
        List<double> tiemposSecuenciales = new();

        Console.WriteLine("\n");
        Console.WriteLine(" SIMULACION SECUENCIAL");

        for (int repeticion = 1; repeticion <= Repeticiones; repeticion++)
        {
            LimpiarMemoria();

            double tiempo = MedirSecuencial(
                TamañoPoblacion,
                DiasSimulacion,
                Semilla);

            tiemposSecuenciales.Add(tiempo);

            Console.WriteLine(
                $"Repeticion {repeticion}: {tiempo:F4} segundos");

            resultados.Add((
                "Secuencial",
                1,
                repeticion,
                tiempo,
                0,
                "Individual"));
        }

        double promedioSecuencial = CalcularPromedio(tiemposSecuenciales);

        Console.WriteLine($"Promedio secuencial: {promedioSecuencial:F4} segundos");

        resultados.Add((
            "Secuencial",
            1,
            0,
            promedioSecuencial,
            1.0,
            "Promedio"));

        // Mediciones paralelas.
        foreach (int nucleos in configuraciones)
        {
            List<double> tiemposParalelos = new();

            Console.WriteLine("\n");
            Console.WriteLine($" SIMULACION PARALELA - {nucleos} NUCLEO(S)");

            for (int repeticion = 1; repeticion <= Repeticiones; repeticion++)
            {
                LimpiarMemoria();

                double tiempo = MedirParalelo(
                    TamañoPoblacion,
                    DiasSimulacion,
                    Semilla,
                    nucleos);

                tiemposParalelos.Add(tiempo);

                Console.WriteLine(
                    $"Repeticion {repeticion}: {tiempo:F4} segundos");

                resultados.Add((
                    "Paralela",
                    nucleos,
                    repeticion,
                    tiempo,
                    0,
                    "Individual"));
            }

            double promedioParalelo = CalcularPromedio(tiemposParalelos);

            double speedup = promedioSecuencial / promedioParalelo;

            Console.WriteLine($"Promedio: {promedioParalelo:F4} segundos");
            Console.WriteLine($"Speedup: {speedup:F4}x");

            resultados.Add((
                "Paralela",
                nucleos,
                0,
                promedioParalelo,
                speedup,
                "Promedio"));
        }

        // Mostrar resumen.
        Console.WriteLine("\n");
        Console.WriteLine(" RESUMEN DE RESULTADOS PROMEDIO");

        Console.WriteLine(
            $"{"Version",-15} {"Nucleos",-10} {"Tiempo (s)",-15} {"Speedup",-10}");

        foreach (var resultado in resultados)
        {
            if (resultado.TipoRegistro == "Promedio")
            {
                Console.WriteLine(
                    $"{resultado.Version,-15} " +
                    $"{resultado.Nucleos,-10} " +
                    $"{resultado.Tiempo,-15:F4} " +
                    $"{resultado.Speedup,-10:F4}");
            }
        }

        // Exportar resultados.
        string ruta = Path.Combine(
            AppContext.BaseDirectory,
            "benchmark_promedios.csv");

        using (StreamWriter escritor = new(ruta))
        {
            escritor.WriteLine(
                "Version,Nucleos,Repeticion,TipoRegistro,TiempoSegundos,Speedup");

            foreach (var resultado in resultados)
            {
                escritor.WriteLine(
                    $"{resultado.Version}," +
                    $"{resultado.Nucleos}," +
                    $"{resultado.Repeticion}," +
                    $"{resultado.TipoRegistro}," +
                    $"{resultado.Tiempo.ToString("F4", CultureInfo.InvariantCulture)}," +
                    $"{resultado.Speedup.ToString("F4", CultureInfo.InvariantCulture)}");
            }
        }

        Console.WriteLine("\nArchivo CSV generado:");
        Console.WriteLine(ruta);

        Console.WriteLine("\nBenchmark finalizado.");
    }

    static void GenerarEstadisticas()
    {
        const int TamañoPoblacion = 1000;
        const int DiasSimulacion = 365;
        const int Semilla = 12345;
        const int Nucleos = 4;

        Console.WriteLine(" GENERACION DE ESTADISTICAS Y R0");

        var secuencial = new SimulacionSIR(
            TamañoPoblacion,
            Semilla);

        var paralelo = new SimulacionSIRParalela(
            TamañoPoblacion,
            Semilla);

        for (int dia = 1; dia <= DiasSimulacion; dia++)
        {
            secuencial.SimularDia();
            paralelo.SimularDia(Nucleos);

            Console.WriteLine($"Dia {dia} procesado.");
        }

        var historialSecuencial = secuencial.ObtenerHistorial();
        var historialParalelo = paralelo.ObtenerHistorial();

        bool resultadosIguales =
            historialSecuencial.Count == historialParalelo.Count;

        if (resultadosIguales)
        {
            for (int i = 0; i < historialSecuencial.Count; i++)
            {
                var s = historialSecuencial[i];
                var p = historialParalelo[i];

                if (s.Dia != p.Dia ||
                    s.Susceptibles != p.Susceptibles ||
                    s.Infectados != p.Infectados ||
                    s.Recuperados != p.Recuperados ||
                    s.Fallecidos != p.Fallecidos ||
                    s.InfectadosAcumulados != p.InfectadosAcumulados ||
                    Math.Abs(s.R0 - p.R0) > 0.0000001)
                {
                    resultadosIguales = false;
                    break;
                }
            }
        }

        Console.WriteLine("\n");
        Console.WriteLine(" VERIFICACION DE RESULTADOS");

        if (resultadosIguales)
        {
            Console.WriteLine(
                "EXITO: Los resultados secuenciales y paralelos coinciden.");
        }
        else
        {
            Console.WriteLine(
                "ERROR: Los resultados de ambas simulaciones no coinciden.");
        }

        ExportadorCSV.Exportar(
            historialSecuencial,
            "estadisticas_secuencial.csv");

        ExportadorCSV.Exportar(
            historialParalelo,
            "estadisticas_paralelo.csv");

        Console.WriteLine("\nR0 teorico: 6.0150");
        Console.WriteLine($"Dias registrados: {historialSecuencial.Count}");

        Console.WriteLine("\nGeneracion de estadisticas finalizada.");
    }

    static double MedirSecuencial(int tamaño, int dias, int semilla)
    {
        var simulacion = new SimulacionSIR(tamaño, semilla);

        Stopwatch cronometro = Stopwatch.StartNew();

        for (int dia = 0; dia < dias; dia++)
        {
            simulacion.SimularDia();
        }

        cronometro.Stop();

        return cronometro.Elapsed.TotalSeconds;
    }

    static double MedirParalelo(
        int tamaño,
        int dias,
        int semilla,
        int nucleos)
    {
        var simulacion = new SimulacionSIRParalela(tamaño, semilla);

        Stopwatch cronometro = Stopwatch.StartNew();

        for (int dia = 0; dia < dias; dia++)
        {
            simulacion.SimularDia(nucleos);
        }

        cronometro.Stop();

        return cronometro.Elapsed.TotalSeconds;
    }

    static double CalcularPromedio(List<double> tiempos)
    {
        double suma = 0;

        foreach (double tiempo in tiempos)
        {
            suma += tiempo;
        }

        return suma / tiempos.Count;
    }

    static void LimpiarMemoria()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }
}
