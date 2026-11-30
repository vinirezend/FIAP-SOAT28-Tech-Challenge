namespace Oficina.Domain.Enum
{
    /// <summary>
    /// Situação de uma etapa do fluxo da OS em relação ao status atual.
    /// </summary>
    public enum SituacaoEtapa
    {
        Pendente,
        Atual,
        Concluida,

        /// <summary>Etapa pulada no fluxo (ex.: Em execução quando o orçamento é recusado).</summary>
        NaoRealizada
    }
}
