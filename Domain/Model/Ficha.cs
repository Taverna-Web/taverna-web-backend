namespace Domain.Model;

public class Ficha
{
    public int IdFicha { get; set; }
    public required int IdUsuario { get; set; }
    public required string NomePersonagem { get; set; }
    public required int Vida { get; set; }
    public required int MaximoVida { get; set; }
    public required int Energia { get; set; }
    public required int MaximoEnergia { get; set; }
    public required int Nivel { get; set; }
    public int? Experiencia { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
