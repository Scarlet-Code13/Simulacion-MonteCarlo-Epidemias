
using System;
using System.IO;
using SimulacionEpidemias.Modelos;

namespace SimulacionEpidemias.Servicios;

public class ExportadorEstados
{
    public static void Exportar(
        EstadoPersona[,] poblacion,
        int dia,
        string nombreSimulacion)
    {
        int filas = poblacion.GetLength(0);
        int columnas = poblacion.GetLength(1);

        string carpeta = Path.Combine(
            AppContext.BaseDirectory,
            "Capturas",
            nombreSimulacion);

        Directory.CreateDirectory(carpeta);

        string nombreArchivo = $"dia_{dia:D3}.bin";

        string ruta = Path.Combine(carpeta, nombreArchivo);

        byte[] datos = new byte[filas * columnas];

        int posicion = 0;

        for (int fila = 0; fila < filas; fila++)
        {
            for (int columna = 0; columna < columnas; columna++)
            {
                datos[posicion++] = (byte)poblacion[fila, columna];
            }
        }

        using BinaryWriter escritor = new(
            File.Open(ruta, FileMode.Create));

        escritor.Write(filas);
        escritor.Write(columnas);
        escritor.Write(dia);
        escritor.Write(datos);

    }
}
