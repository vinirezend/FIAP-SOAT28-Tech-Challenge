using Oficina.Domain.Enum;

namespace Oficina.Application.UseCases.Acompanhamento.Dtos;

/// <summary>
/// Uma etapa do fluxo da OS. Só dados: o nome exibido ao cliente é responsabilidade do presenter.
/// </summary>
public sealed record AcompanhamentoOrdemServicoEtapaOutput
{
    public StatusOs Status { get; init; }
    public SituacaoEtapa Situacao { get; init; }

    /// <summary>Última vez que a OS entrou nesta etapa (UTC); null se não passou por ela.</summary>
    public DateTime? Data { get; init; }
}
