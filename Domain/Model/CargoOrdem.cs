using Domain.Enums.Ordem;

namespace Domain.Model;

public class CargoOrdem
{
    public required int IdFicha { get; set; }
    public required ClassesOrdemEnum Classe { get; set; }
    public required SubClassesOrdemEnum SubClasse { get; set; }
    public required OrigensOrdemEnum Origem { get; set; }
}
