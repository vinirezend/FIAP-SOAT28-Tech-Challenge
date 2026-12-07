using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.ValueObjects;

namespace Oficina.Tests.Domain.Entities;

/// <summary>
/// Regra das etapas do fluxo e da recusa do orçamento, calculadas pela própria OS a partir do histórico.
/// </summary>
public class OrdemServicoEtapasTests
{
    private static readonly DateTime Recebida = new(2026, 10, 27, 12, 0, 0);
    private static readonly DateTime Diagnostico = new(2026, 10, 28, 13, 0, 0);
    private static readonly DateTime Aguardando = new(2026, 10, 29, 14, 0, 0);

    private static OrdemServico Os(StatusOs? status) => OrdemServico.Reconstituir(1, 3, null, null, 0m, status);

    private static OrdemServicoStatus Historico(int id, StatusOs status, DateTime data) =>
        OrdemServicoStatus.Reconstituir(id, 1, status, 2, data);

    private static EtapaOrdemServico Etapa(IReadOnlyList<EtapaOrdemServico> etapas, StatusOs status) =>
        etapas.Single(e => e.Status == status);

    private static OrdemServicoStatus[] HistoricoRecusado() =>
    [
        Historico(1, StatusOs.Recebida, Recebida),
        Historico(2, StatusOs.EmDiagnostico, Diagnostico),
        Historico(3, StatusOs.AguardandoAprovacao, Aguardando),
        Historico(4, StatusOs.Finalizada, Aguardando.AddHours(1))
    ];

    private static OrdemServicoStatus[] HistoricoAprovado() =>
    [
        Historico(1, StatusOs.Recebida, Recebida),
        Historico(2, StatusOs.EmDiagnostico, Diagnostico),
        Historico(3, StatusOs.AguardandoAprovacao, Aguardando),
        Historico(4, StatusOs.EmExecucao, Aguardando.AddHours(1)),
        Historico(5, StatusOs.Finalizada, Aguardando.AddHours(5))
    ];

    #region ObterEtapas

    [Fact]
    public void ObterEtapas_DeveRetornarUmaEtapaPorStatusNaOrdemDoFluxo()
    {
        var etapas = Os(StatusOs.Recebida).ObterEtapas([Historico(1, StatusOs.Recebida, Recebida)]);

        Assert.Equal(System.Enum.GetValues<StatusOs>(), etapas.Select(e => e.Status));
    }

    [Fact]
    public void ObterEtapas_AguardandoAprovacao_DeveMarcarEtapasConcluidasAtualEPendentes()
    {
        var etapas = Os(StatusOs.AguardandoAprovacao).ObterEtapas(
        [
            Historico(1, StatusOs.Recebida, Recebida),
            Historico(2, StatusOs.EmDiagnostico, Diagnostico),
            Historico(3, StatusOs.AguardandoAprovacao, Aguardando)
        ]);

        Assert.Equal(new EtapaOrdemServico(StatusOs.Recebida, SituacaoEtapa.Concluida, Recebida), Etapa(etapas, StatusOs.Recebida));
        Assert.Equal(SituacaoEtapa.Concluida, Etapa(etapas, StatusOs.EmDiagnostico).Situacao);
        Assert.Equal(new EtapaOrdemServico(StatusOs.AguardandoAprovacao, SituacaoEtapa.Atual, Aguardando), Etapa(etapas, StatusOs.AguardandoAprovacao));
        Assert.Equal(new EtapaOrdemServico(StatusOs.EmExecucao, SituacaoEtapa.Pendente, null), Etapa(etapas, StatusOs.EmExecucao));
        Assert.Equal(SituacaoEtapa.Pendente, Etapa(etapas, StatusOs.Entregue).Situacao);
    }

    [Fact]
    public void ObterEtapas_OrcamentoRecusado_DeveMarcarExecucaoComoNaoRealizada()
    {
        var etapas = Os(StatusOs.Finalizada).ObterEtapas(HistoricoRecusado());

        Assert.Equal(SituacaoEtapa.NaoRealizada, Etapa(etapas, StatusOs.EmExecucao).Situacao);
        Assert.Null(Etapa(etapas, StatusOs.EmExecucao).Data);
        Assert.Equal(SituacaoEtapa.Atual, Etapa(etapas, StatusOs.Finalizada).Situacao);
    }

    [Fact]
    public void ObterEtapas_StatusRepetidoNoHistorico_DeveUsarAUltimaData()
    {
        var etapas = Os(StatusOs.EmDiagnostico).ObterEtapas(
        [
            Historico(1, StatusOs.Recebida, Recebida),
            Historico(2, StatusOs.Recebida, Diagnostico),
            Historico(3, StatusOs.EmDiagnostico, Aguardando)
        ]);

        Assert.Equal(Diagnostico, Etapa(etapas, StatusOs.Recebida).Data);
    }

    [Fact]
    public void ObterEtapas_OsSemStatus_DeveMarcarTodasComoPendentes()
    {
        var etapas = Os(null).ObterEtapas([]);

        Assert.All(etapas, e => Assert.Equal(SituacaoEtapa.Pendente, e.Situacao));
    }

    #endregion

    #region OrcamentoFoiRecusado

    [Theory]
    [InlineData(StatusOs.Finalizada)]
    [InlineData(StatusOs.Entregue)]
    public void OrcamentoFoiRecusado_FinalizadaSemExecucao_DeveRetornarTrue(StatusOs status)
    {
        Assert.True(Os(status).OrcamentoFoiRecusado(HistoricoRecusado()));
    }

    [Fact]
    public void OrcamentoFoiRecusado_FinalizadaAposExecucao_DeveRetornarFalse()
    {
        Assert.False(Os(StatusOs.Finalizada).OrcamentoFoiRecusado(HistoricoAprovado()));
    }

    [Theory]
    [InlineData(StatusOs.Recebida)]
    [InlineData(StatusOs.EmDiagnostico)]
    [InlineData(StatusOs.AguardandoAprovacao)]
    public void OrcamentoFoiRecusado_OsAindaNaoFinalizada_DeveRetornarFalse(StatusOs status)
    {
        Assert.False(Os(status).OrcamentoFoiRecusado([Historico(1, StatusOs.Recebida, Recebida)]));
    }

    #endregion
}
