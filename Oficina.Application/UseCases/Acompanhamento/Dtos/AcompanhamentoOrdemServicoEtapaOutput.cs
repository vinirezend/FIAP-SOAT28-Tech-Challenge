namespace Oficina.Application.UseCases.Acompanhamento.Dtos;

public sealed record AcompanhamentoOrdemServicoEtapaOutput
{
    public int IdStatus { get; init; }
    public string Nome { get; init; } = string.Empty;
    public SituacaoEtapa Situacao { get; init; }

    /// <summary>Última vez que a OS entrou nesta etapa (UTC); null se não passou por ela.</summary>
    public DateTime? Data { get; init; }
}
