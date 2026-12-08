
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SimulacionEpidemias.Modelos;

namespace SimulacionEpidemias.Paralelo;

public class SimulacionSIRParalela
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

    public SimulacionSIRParalela(int tamaño, int semilla = 12345)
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

	public void SimularDia(int numeroNucleos)
	{
		if (numeroNucleos <= 0)
			throw new ArgumentException(
				"El número de núcleos debe ser mayor que cero.");

		EstadoPersona[,] nuevaPoblacion =
			new EstadoPersona[Tamaño, Tamaño];

		int siguienteDia = DiaActual + 1;

		int numeroBloques =
			Math.Min(Tamaño, numeroNucleos * 4);

		int susceptibles = 0;
		int infectados = 0;
		int recuperados = 0;
		int fallecidos = 0;
		int nuevosContagios = 0;

		ParallelOptions opciones = new()
		{
			MaxDegreeOfParallelism = numeroNucleos
		};

		Parallel.For(0, numeroBloques, opciones, bloque =>
		{
			int inicio = bloque * Tamaño / numeroBloques;
			int fin = (bloque + 1) * Tamaño / numeroBloques;

			int filasBloque = fin - inicio;

			// Preparar bloque con filas fantasma.
			EstadoPersona[,] bloqueLocal =
				new EstadoPersona[filasBloque + 2, Tamaño];

			for (int filaGlobal = Math.Max(0, inicio - 1);
				 filaGlobal < Math.Min(Tamaño, fin + 1);
				 filaGlobal++)
			{
				int filaLocal = filaGlobal - inicio + 1;

				for (int columna = 0; columna < Tamaño; columna++)
				{
					bloqueLocal[filaLocal, columna] =
						poblacion[filaGlobal, columna];
				}
			}

			int susLocales = 0;
			int infLocales = 0;
			int recLocales = 0;
			int falLocales = 0;
			int contagiosLocales = 0;

			// Procesar las filas del bloque.
			for (int filaLocal = 1;
				 filaLocal <= filasBloque;
				 filaLocal++)
			{
				int filaGlobal = inicio + filaLocal - 1;

				for (int columna = 0; columna < Tamaño; columna++)
				{
					EstadoPersona estado =
						bloqueLocal[filaLocal, columna];

					EstadoPersona nuevoEstado = estado;

					if (estado == EstadoPersona.Susceptible)
					{
						int vecinosInfectados = 0;

						for (int df = -1; df <= 1; df++)
						{
							for (int dc = -1; dc <= 1; dc++)
							{
								if (df == 0 && dc == 0)
									continue;

								int filaVecino = filaGlobal + df;
								int columnaVecino = columna + dc;

								if (filaVecino >= 0 &&
									filaVecino < Tamaño &&
									columnaVecino >= 0 &&
									columnaVecino < Tamaño)
								{
									if (bloqueLocal[
										filaLocal + df,
										columnaVecino] ==
										EstadoPersona.Infectado)
									{
										vecinosInfectados++;
									}
								}
							}
						}

						if (vecinosInfectados > 0)
						{
							double probabilidadTotal =
								1 - Math.Pow(
									1 - ProbabilidadContagio,
									vecinosInfectados);

							double aleatorio = ObtenerAleatorio(
								siguienteDia,
								filaGlobal,
								columna,
								1);

							if (aleatorio < probabilidadTotal)
							{
								nuevoEstado = EstadoPersona.Infectado;
								contagiosLocales++;
							}
						}
					}
					else if (estado == EstadoPersona.Infectado)
					{
						double resultado = ObtenerAleatorio(
							siguienteDia,
							filaGlobal,
							columna,
							2);

						if (resultado < ProbabilidadMuerte)
						{
							nuevoEstado = EstadoPersona.Fallecido;
						}
						else if (resultado <
							ProbabilidadMuerte +
							ProbabilidadRecuperacion)
						{
							nuevoEstado = EstadoPersona.Recuperado;
						}
					}

					nuevaPoblacion[filaGlobal, columna] = nuevoEstado;

					switch (nuevoEstado)
					{
						case EstadoPersona.Susceptible:
							susLocales++;
							break;

						case EstadoPersona.Infectado:
							infLocales++;
							break;

						case EstadoPersona.Recuperado:
							recLocales++;
							break;

						case EstadoPersona.Fallecido:
							falLocales++;
							break;
					}
				}
			}

			// Reducción de estadísticas entre bloques.
			Interlocked.Add(ref susceptibles, susLocales);
			Interlocked.Add(ref infectados, infLocales);
			Interlocked.Add(ref recuperados, recLocales);
			Interlocked.Add(ref fallecidos, falLocales);
			Interlocked.Add(ref nuevosContagios, contagiosLocales);
		});

		poblacion = nuevaPoblacion;

		DiaActual = siguienteDia;
		InfectadosAcumulados += nuevosContagios;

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
    public EstadoPersona[,] ObtenerCopiaPoblacion()
    {
        return (EstadoPersona[,])poblacion.Clone();
    }

    public IReadOnlyList<EstadisticaDia> ObtenerHistorial()
	{
		return historial.AsReadOnly();
	}

	public void MostrarEstadisticas()
	{
		if (historial.Count == 0)
			return;

		EstadisticaDia estadistica = historial[^1];

		Console.WriteLine($"Susceptibles: {estadistica.Susceptibles}");
		Console.WriteLine($"Infectados: {estadistica.Infectados}");
		Console.WriteLine($"Recuperados: {estadistica.Recuperados}");
		Console.WriteLine($"Fallecidos: {estadistica.Fallecidos}");
		Console.WriteLine($"Infectados acumulados: {estadistica.InfectadosAcumulados}");
		Console.WriteLine($"Total: {Tamaño * Tamaño}");
	}
}
