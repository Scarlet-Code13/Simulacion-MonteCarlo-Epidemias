
using System;
using System.IO;
using SimulacionEpidemias.Paralelo;

namespace SimulacionEpidemias.Servicios;

public class GeneradorCapturas
{
    public static void Ejecutar()
    {
        const int TamañoPoblacion = 1000;
        const int DiasSimulacion = 365;
        const int Semilla = 12345;
        const int Nucleos = 4;
        const int IntervaloCaptura = 7;

        var secuencial = new SimulacionSIR(
            TamañoPoblacion,
            Semilla);

        var paralelo = new SimulacionSIRParalela(
            TamañoPoblacion,
            Semilla);

        Console.WriteLine(" GENERACION DE CAPTURAS DE LA EPIDEMIA");

        Console.WriteLine($"Poblacion: {TamañoPoblacion} x {TamañoPoblacion}");
        Console.WriteLine($"Dias: {DiasSimulacion}");
        Console.WriteLine($"Intervalo de captura: {IntervaloCaptura} dias");

        string carpeta = Path.Combine(
            AppContext.BaseDirectory,
            "Capturas");

        Directory.CreateDirectory(carpeta);

        // Guardar el estado inicial.
        GuardarCapturas(secuencial, paralelo, 0);

        for (int dia = 1; dia <= DiasSimulacion; dia++)
        {
            secuencial.SimularDia();
            paralelo.SimularDia(Nucleos);

            if (dia % IntervaloCaptura == 0 ||
                dia == DiasSimulacion)
            {
                GuardarCapturas(secuencial, paralelo, dia);

                Console.WriteLine(
                    $"Capturas del dia {dia} guardadas.");
            }
        }

        Console.WriteLine("\n");
        Console.WriteLine(" GENERACION COMPLETADA");

        Console.WriteLine(
            "Carpeta de resultados:");

        Console.WriteLine(carpeta);
    }

    private static void GuardarCapturas(
        SimulacionSIR secuencial,
        SimulacionSIRParalela paralelo,
        int dia)
    {
        ExportadorEstados.Exportar(
            secuencial.ObtenerCopiaPoblacion(),
            dia,
            "Secuencial");

        ExportadorEstados.Exportar(
            paralelo.ObtenerCopiaPoblacion(),
            dia,
            "Paralela");
    }
}
