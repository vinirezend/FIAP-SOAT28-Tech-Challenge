namespace Oficina.Application.UseCases.Acompanhamento.Dtos;

/// <summary>
/// Andamento da OS como o cliente vê: status atual e etapas do fluxo.
/// </summary>
public sealed record AcompanhamentoOrdemServicoOutput
{
    public int IdOs { get; init; }
    public int? IdStatus { get; init; }
    public string? Status { get; init; }
    public string? DescricaoStatus { get; init; }
    public string ClienteNome { get; init; } = string.Empty;
    public string ClienteEmail { get; init; } = string.Empty;
    public string Placa { get; init; } = string.Empty;
    public string Marca { get; init; } = string.Empty;
    public string Modelo { get; init; } = string.Empty;
    public int Ano { get; init; }
    public DateTime? DataInicio { get; init; }
    public DateTime? DataFim { get; init; }
    public decimal ValorTotal { get; init; }
    public IReadOnlyList<AcompanhamentoOrdemServicoEtapaOutput> Etapas { get; init; } = [];
}
