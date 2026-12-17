using Domain.Enums.Ordem;

namespace Domain.Model;

public class ElementosOrdem
{
    public required int IdPoder { get; set; }
    public required ElementosOrdemEnum Elemento { get; set; }
}
