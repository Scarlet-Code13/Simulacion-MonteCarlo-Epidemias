
using System;
using System.Collections.Generic;
using SimulacionEpidemias.Modelos;

namespace SimulacionEpidemias.Servicios;

public class SimulacionSIR
{
    private EstadoPersona[,] poblacion;
    private readonly int semilla;
    private readonly List<EstadisticaDia> historial = new();

    public int Tamaño { get; }
    public int DiaActual { get; private set; }
    public int InfectadosAcumulados { get; private set; }

    private const double ProbabilidadContagio = 0.25;
    private const double ProbabilidadRecuperacion = 0.10;
    private const double ProbabilidadMuerte = 0.01;
    private const double R0Teorico =
    8.0 * ProbabilidadContagio /
    (ProbabilidadContagio +
     ProbabilidadRecuperacion +
     ProbabilidadMuerte -
     ProbabilidadContagio *
     (ProbabilidadRecuperacion + ProbabilidadMuerte));

    public SimulacionSIR(int tamaño, int semilla = 12345)
    {
        if (tamaño <= 0)
            throw new ArgumentException(
                "El tamaño debe ser mayor que cero.");

        Tamaño = tamaño;
        this.semilla = semilla;

        poblacion = new EstadoPersona[tamaño, tamaño];

        InicializarPoblacion();
    }

    private void InicializarPoblacion()
    {
        for (int fila = 0; fila < Tamaño; fila++)
        {
            for (int columna = 0; columna < Tamaño; columna++)
            {
                poblacion[fila, columna] =
                    EstadoPersona.Susceptible;
            }
        }

        poblacion[Tamaño / 2, Tamaño / 2] =
            EstadoPersona.Infectado;

        InfectadosAcumulados = 1;
    }

    public void SimularDia()
    {
        EstadoPersona[,] nuevaPoblacion =
            new EstadoPersona[Tamaño, Tamaño];

        int siguienteDia = DiaActual + 1;
        int nuevosContagios = 0;

        for (int fila = 0; fila < Tamaño; fila++)
        {
            for (int columna = 0; columna < Tamaño; columna++)
            {
                EstadoPersona estado = poblacion[fila, columna];
                EstadoPersona nuevoEstado = estado;

                if (estado == EstadoPersona.Susceptible)
                {
                    int vecinosInfectados =
                        ContarVecinosInfectados(fila, columna);

                    if (vecinosInfectados > 0)
                    {
                        double probabilidadTotal =
                            1 - Math.Pow(
                                1 - ProbabilidadContagio,
                                vecinosInfectados);

                        double aleatorio = ObtenerAleatorio(
                            siguienteDia, fila, columna, 1);

                        if (aleatorio < probabilidadTotal)
                        {
                            nuevoEstado = EstadoPersona.Infectado;
                            nuevosContagios++;
                        }
                    }
                }
                else if (estado == EstadoPersona.Infectado)
                {
                    double resultado = ObtenerAleatorio(
                        siguienteDia, fila, columna, 2);

                    if (resultado < ProbabilidadMuerte)
                    {
                        nuevoEstado = EstadoPersona.Fallecido;
                    }
                    else if (resultado <
                        ProbabilidadMuerte + ProbabilidadRecuperacion)
                    {
                        nuevoEstado = EstadoPersona.Recuperado;
                    }
                }

                nuevaPoblacion[fila, columna] = nuevoEstado;
            }
        }

        poblacion = nuevaPoblacion;

        DiaActual = siguienteDia;
        InfectadosAcumulados += nuevosContagios;

        RegistrarEstadisticas();
    }

    private int ContarVecinosInfectados(int fila, int columna)
    {
        int contador = 0;

        for (int df = -1; df <= 1; df++)
        {
            for (int dc = -1; dc <= 1; dc++)
            {
                if (df == 0 && dc == 0)
                    continue;

                int filaVecino = fila + df;
                int columnaVecino = columna + dc;

                if (filaVecino >= 0 &&
                    filaVecino < Tamaño &&
                    columnaVecino >= 0 &&
                    columnaVecino < Tamaño)
                {
                    if (poblacion[filaVecino, columnaVecino] ==
                        EstadoPersona.Infectado)
                    {
                        contador++;
                    }
                }
            }
        }

        return contador;
    }

    private double ObtenerAleatorio(
        int dia, int fila, int columna, ulong tipo)
    {
        unchecked
        {
            ulong valor = (uint)semilla;

            valor ^= (ulong)(uint)dia * 0x9E3779B97F4A7C15UL;
            valor ^= (ulong)(uint)fila * 0xBF58476D1CE4E5B9UL;
            valor ^= (ulong)(uint)columna * 0x94D049BB133111EBUL;
            valor ^= tipo * 0xD6E8FEB86659FD93UL;

            valor += 0x9E3779B97F4A7C15UL;
            valor = (valor ^ (valor >> 30)) * 0xBF58476D1CE4E5B9UL;
            valor = (valor ^ (valor >> 27)) * 0x94D049BB133111EBUL;
            valor ^= valor >> 31;

            return (valor >> 11) *
                (1.0 / 9007199254740992.0);
        }
    }

    private void RegistrarEstadisticas()
    {
        int susceptibles = 0;
        int infectados = 0;
        int recuperados = 0;
        int fallecidos = 0;

        foreach (EstadoPersona estado in poblacion)
        {
            switch (estado)
            {
                case EstadoPersona.Susceptible:
                    susceptibles++;
                    break;

                case EstadoPersona.Infectado:
                    infectados++;
                    break;

                case EstadoPersona.Recuperado:
                    recuperados++;
                    break;

                case EstadoPersona.Fallecido:
                    fallecidos++;
                    break;
            }
        }

        historial.Add(new EstadisticaDia
        {
            Dia = DiaActual,
            Susceptibles = susceptibles,
            Infectados = infectados,
            Recuperados = recuperados,
            Fallecidos = fallecidos,
            InfectadosAcumulados = InfectadosAcumulados,
            R0 = R0Teorico
        });
    }
    public EstadoPersona[,] ObtenerCopiaPoblacion()
    {
        return (EstadoPersona[,])poblacion.Clone();
    }

    public IReadOnlyList<EstadisticaDia> ObtenerHistorial()
    {
        return historial.AsReadOnly();
    }
}
