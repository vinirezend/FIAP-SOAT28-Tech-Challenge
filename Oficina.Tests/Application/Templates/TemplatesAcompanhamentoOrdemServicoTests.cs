using Oficina.Application.UseCases.Acompanhamento.Dtos;
using Oficina.Application.Templates;
using Oficina.Domain.Enum;

namespace Oficina.Tests.Application.Templates;

public class TemplatesAcompanhamentoOrdemServicoTests
{
    private static AcompanhamentoOrdemServicoOutput Acompanhamento(StatusOs? status, string modelo = "Gol", bool orcamentoRecusado = false) => new()
    {
        IdOs = 1,
        Status = status,
        OrcamentoRecusado = orcamentoRecusado,
        ClienteNome = "Lucas Ferreira",
        ClienteEmail = "lucas@example.com",
        Placa = "FFF2026",
        Marca = "Volkswagen",
        Modelo = modelo,
        Ano = 2019,
        ValorTotal = 331.6m,
        Etapas =
        [
            new() { Status = StatusOs.Recebida, Situacao = SituacaoEtapa.Concluida, Data = new DateTime(2026, 10, 27, 12, 0, 0) },
            new() { Status = StatusOs.EmDiagnostico, Situacao = SituacaoEtapa.Atual, Data = new DateTime(2026, 10, 28, 13, 0, 0) },
            new() { Status = StatusOs.AguardandoAprovacao, Situacao = SituacaoEtapa.Pendente },
            new() { Status = StatusOs.EmExecucao, Situacao = SituacaoEtapa.NaoRealizada }
        ]
    };

    #region DescreverStatus

    [Theory]
    [InlineData(StatusOs.EmDiagnostico)]
    [InlineData(StatusOs.Finalizada)]
    [InlineData(StatusOs.Entregue)]
    public void DescreverStatus_SemRecusa_DeveUsarDescricaoDoStatus(StatusOs status)
    {
        Assert.Equal(TemplatesAcompanhamentoOrdemServico.DescricaoStatus(status),
            TemplatesAcompanhamentoOrdemServico.DescreverStatus(Acompanhamento(status)));
    }

    [Fact]
    public void DescreverStatus_FinalizadaPorRecusa_DeveUsarDescricaoDeRecusa()
    {
        Assert.Equal(TemplatesAcompanhamentoOrdemServico.DescricaoOrcamentoRecusado,
            TemplatesAcompanhamentoOrdemServico.DescreverStatus(Acompanhamento(StatusOs.Finalizada, orcamentoRecusado: true)));
    }

    [Fact]
    public void DescreverStatus_EntreguePorRecusa_DeveUsarDescricaoDoEntregue()
    {
        // Depois de retirado, o cliente vê a mensagem de entrega mesmo que o orçamento tenha sido recusado
        Assert.Equal(TemplatesAcompanhamentoOrdemServico.DescricaoStatus(StatusOs.Entregue),
            TemplatesAcompanhamentoOrdemServico.DescreverStatus(Acompanhamento(StatusOs.Entregue, orcamentoRecusado: true)));
    }

    [Fact]
    public void DescreverStatus_OsSemStatus_DeveRetornarNull()
    {
        Assert.Null(TemplatesAcompanhamentoOrdemServico.DescreverStatus(Acompanhamento(null)));
    }

    #endregion

    [Fact]
    public void GerarPagina_DeveExibirStatusEtapasEDatasNoHorarioDeBrasilia()
    {
        var html = TemplatesAcompanhamentoOrdemServico.GerarPagina(Acompanhamento(StatusOs.EmDiagnostico));

        Assert.Contains("Ordem de serviço nº 1", html);
        Assert.Contains("Volkswagen Gol (FFF2026)", html);
        Assert.Contains("Em diagnóstico", html);
        Assert.Contains("Aguardando aprovação", html);
        // 12:00 UTC -> 09:00 em Brasília
        Assert.Contains("27/10/2026 09:00", html);
    }

    [Fact]
    public void GerarPagina_AntesDoOrcamento_NaoDeveExibirValor()
    {
        var html = TemplatesAcompanhamentoOrdemServico.GerarPagina(Acompanhamento(StatusOs.EmDiagnostico));

        Assert.DoesNotContain("Valor do orçamento", html);
    }

    [Fact]
    public void GerarPagina_AposOrcamento_DeveExibirValor()
    {
        var html = TemplatesAcompanhamentoOrdemServico.GerarPagina(Acompanhamento(StatusOs.AguardandoAprovacao));

        Assert.Contains("Valor do orçamento", html);
        Assert.Contains(TemplatesOrcamento.FormatarMoeda(331.6m), html);
    }

    [Fact]
    public void GerarPagina_DadosComHtml_DeveCodificar()
    {
        var html = TemplatesAcompanhamentoOrdemServico.GerarPagina(Acompanhamento(StatusOs.EmDiagnostico, "<script>x</script>"));

        Assert.DoesNotContain("<script>", html);
        Assert.Contains("&lt;script&gt;", html);
    }

    [Fact]
    public void GerarPagina_EtapaNaoRealizada_DeveExibirNaoRealizada()
    {
        var html = TemplatesAcompanhamentoOrdemServico.GerarPagina(Acompanhamento(StatusOs.EmDiagnostico));

        Assert.Contains("Em execução", html);
        Assert.Contains("Não realizada", html);
    }

    [Fact]
    public void GerarPagina_OsSemStatus_DeveExibirSemStatusESemValor()
    {
        var html = TemplatesAcompanhamentoOrdemServico.GerarPagina(Acompanhamento(null));

        Assert.Contains("Sem status", html);
        Assert.DoesNotContain("Valor do orçamento", html);
    }
}
