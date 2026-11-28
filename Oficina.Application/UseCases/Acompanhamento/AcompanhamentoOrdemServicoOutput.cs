namespace Oficina.Application.UseCases.Acompanhamento;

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

public sealed record AcompanhamentoOrdemServicoEtapaOutput
{
    public int IdStatus { get; init; }
    public string Nome { get; init; } = string.Empty;
    public SituacaoEtapa Situacao { get; init; }

    /// <summary>Última vez que a OS entrou nesta etapa (UTC); null se não passou por ela.</summary>
    public DateTime? Data { get; init; }
}

public enum SituacaoEtapa
{
    Pendente,
    Atual,
    Concluida,

    /// <summary>Etapa pulada no fluxo (ex.: Em execução quando o orçamento é recusado).</summary>
    NaoRealizada
}
