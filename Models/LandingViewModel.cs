namespace ClinicaDentistas.Models;

public class LandingViewModel
{
    public IEnumerable<Especialidade> Especialidades { get; set; } = new List<Especialidade>();
    public IEnumerable<Dentista> Dentistas { get; set; } = new List<Dentista>();
}
