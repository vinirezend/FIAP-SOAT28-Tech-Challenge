using Oficina.Domain.Enum;

namespace Oficina.Domain.ValueObjects
{
    /// <summary>
    /// Uma etapa do fluxo da OS: o status, a situação dele em relação ao status atual e
    /// a última vez que a OS entrou nele (UTC), ou null se não passou por ele.
    /// </summary>
    public sealed record EtapaOrdemServico(StatusOs Status, SituacaoEtapa Situacao, DateTime? Data);
}
