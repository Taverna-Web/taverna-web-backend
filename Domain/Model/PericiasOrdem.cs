using Domain.Enums.Ordem;

namespace Domain.Model;

public class PericiasOrdem
{
    public required int IdFicha { get; set; }
    public required PericiasOrdemEnum Pericia { get; set; }
    public int Valor { get; set; }
    public int Bonus { get; set; }
}

