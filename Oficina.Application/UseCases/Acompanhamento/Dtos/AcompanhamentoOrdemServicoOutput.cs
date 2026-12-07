using Oficina.Domain.Enum;

namespace Oficina.Application.UseCases.Acompanhamento.Dtos;

/// <summary>
/// Andamento da OS: status atual, etapas do fluxo, cliente e veículo.
/// Só dados: nomes e descrições exibidos ao cliente são responsabilidade do presenter.
/// </summary>
public sealed record AcompanhamentoOrdemServicoOutput
{
    public int IdOs { get; init; }
    public StatusOs? Status { get; init; }

    /// <summary>A OS foi finalizada sem passar pela execução (o cliente recusou o orçamento).</summary>
    public bool OrcamentoRecusado { get; init; }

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
