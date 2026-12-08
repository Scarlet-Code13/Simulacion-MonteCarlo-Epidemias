
namespace SimulacionEpidemias.Modelos;

public class EstadisticaDia
{
    public int Dia { get; set; }
    public int Susceptibles { get; set; }
    public int Infectados { get; set; }
    public int Recuperados { get; set; }
    public int Fallecidos { get; set; }
    public int InfectadosAcumulados { get; set; }

    public double R0 { get; set; }
}
