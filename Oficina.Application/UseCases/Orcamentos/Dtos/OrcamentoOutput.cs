using Oficina.Domain.Enum;

namespace Oficina.Application.UseCases.Orcamentos.Dtos;

/// <summary>
/// Orçamento da OS: status atual, cliente, veículo e itens (serviços e insumos) com o total.
/// Montado a partir de OrdemServico, Veiculo, Cliente e dos itens da OS — não mapeia uma única entidade.
/// </summary>
public sealed record OrcamentoOutput
{
    public int IdOs { get; init; }
    public StatusOs? Status { get; init; }
    public string ClienteNome { get; init; } = string.Empty;
    public string ClienteEmail { get; init; } = string.Empty;
    public string Placa { get; init; } = string.Empty;
    public string Marca { get; init; } = string.Empty;
    public string Modelo { get; init; } = string.Empty;
    public int Ano { get; init; }
    public IReadOnlyList<OrcamentoItemOutput> Servicos { get; init; } = [];
    public IReadOnlyList<OrcamentoItemOutput> Insumos { get; init; } = [];
    public decimal ValorTotal { get; init; }
}
