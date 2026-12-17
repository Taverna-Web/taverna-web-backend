namespace Domain.Model;

public class Poderes
{
    public int IdPoder { get; set; }
    public required int IdFicha { get; set; }
    public required string Nome { get; set; }
    public required bool Magia { get; set; }
    public int? NivelPoder { get; set; }
    public int? CustoEnergia { get; set; }
    public string? Descricao { get; set; }
}
