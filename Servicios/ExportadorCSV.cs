
using System.Globalization;
using SimulacionEpidemias.Modelos;

namespace SimulacionEpidemias.Servicios;

public class ExportadorCSV
{
    public static void Exportar(
        IReadOnlyList<EstadisticaDia> historial,
        string nombreArchivo)
    {
        string ruta = Path.Combine(
            AppContext.BaseDirectory,
            nombreArchivo);

        using StreamWriter escritor = new(ruta);

        escritor.WriteLine(
            "Dia,Susceptibles,Infectados,Recuperados,Fallecidos,InfectadosAcumulados,R0");

        foreach (var registro in historial)
        {
            escritor.WriteLine(string.Join(",",
                registro.Dia,
                registro.Susceptibles,
                registro.Infectados,
                registro.Recuperados,
                registro.Fallecidos,
                registro.InfectadosAcumulados,
                registro.R0.ToString(
                    "F4",
                    CultureInfo.InvariantCulture)));
        }

        Console.WriteLine($"\nArchivo CSV generado: {ruta}");
    }
}
