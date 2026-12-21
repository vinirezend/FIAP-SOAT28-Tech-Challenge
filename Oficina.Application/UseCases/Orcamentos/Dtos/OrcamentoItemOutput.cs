namespace Oficina.Application.UseCases.Orcamentos.Dtos;

/// <summary>
/// Um item (serviço ou insumo) do orçamento. Só dados: o nome exibido ao cliente é responsabilidade do presenter.
/// </summary>
public sealed record OrcamentoItemOutput
{
    public string Nome { get; init; } = string.Empty;
    public int Quantidade { get; init; }
    public decimal ValorUnitario { get; init; }
    public decimal ValorTotal { get; init; }
}
