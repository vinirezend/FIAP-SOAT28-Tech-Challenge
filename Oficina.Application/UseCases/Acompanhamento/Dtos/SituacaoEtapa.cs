namespace Oficina.Application.UseCases.Acompanhamento.Dtos;

public enum SituacaoEtapa
{
    Pendente,
    Atual,
    Concluida,

    /// <summary>Etapa pulada no fluxo (ex.: Em execução quando o orçamento é recusado).</summary>
    NaoRealizada
}
