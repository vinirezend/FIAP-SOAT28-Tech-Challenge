using Moq;
using Oficina.Application.Templates;
using Oficina.Application.UseCases.Acompanhamento;
using Oficina.Application.UseCases.Acompanhamento.Dtos;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;
using Oficina.Domain.ValueObjects;

namespace Oficina.Tests.Application.UseCases.Acompanhamento;

public class MontadorAcompanhamentoOrdemServicoTests
{
    private static readonly DateTime Recebida = new(2026, 10, 27, 12, 0, 0);
    private static readonly DateTime Diagnostico = new(2026, 10, 28, 13, 0, 0);
    private static readonly DateTime Aguardando = new(2026, 10, 29, 14, 0, 0);

    private readonly Mock<IOrdemServicoRepository> _ordemServicoRepositoryMock = new();
    private readonly Mock<IVeiculoRepository> _veiculoRepositoryMock = new();
    private readonly Mock<IClienteRepository> _clienteRepositoryMock = new();
    private readonly MontadorAcompanhamentoOrdemServico _sut;

    public MontadorAcompanhamentoOrdemServicoTests()
    {
        _veiculoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Veiculo.Reconstituir(3, 9, Placa.Criar("FFF2026"), "Gol", "Volkswagen", 2019, TipoVeiculo.Carro));
        _clienteRepositoryMock
            .Setup(r => r.ObterPorIdAsync(9, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Cliente.Reconstituir(9, "Lucas Ferreira", Documento.Criar("32887790056"), Email.Criar("lucas@example.com"), Telefone.Criar("(19) 98888-8888")));

        _sut = new MontadorAcompanhamentoOrdemServico(
            _ordemServicoRepositoryMock.Object,
            _veiculoRepositoryMock.Object,
            _clienteRepositoryMock.Object);
    }

    private void ConfigurarOs(StatusOs? status, params OrdemServicoStatus[] historico)
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 331.6m, status));
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterHistoricoStatusAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(historico);
    }

    private static OrdemServicoStatus Historico(int id, StatusOs status, DateTime data) =>
        OrdemServicoStatus.Reconstituir(id, 1, status, 2, data);

    private static AcompanhamentoOrdemServicoEtapaOutput Etapa(AcompanhamentoOrdemServicoOutput acompanhamento, StatusOs status) =>
        acompanhamento.Etapas.Single(e => e.IdStatus == (int)status);

    [Fact]
    public async Task MontarAsync_AguardandoAprovacao_DeveMarcarEtapasConcluidasAtualEPendentes()
    {
        ConfigurarOs(StatusOs.AguardandoAprovacao,
            Historico(1, StatusOs.Recebida, Recebida),
            Historico(2, StatusOs.EmDiagnostico, Diagnostico),
            Historico(3, StatusOs.AguardandoAprovacao, Aguardando));

        var acompanhamento = await _sut.MontarAsync(1);

        Assert.NotNull(acompanhamento);
        Assert.Equal((int)StatusOs.AguardandoAprovacao, acompanhamento.IdStatus);
        Assert.Equal("Aguardando aprovação", acompanhamento.Status);
        Assert.Equal(TemplatesAcompanhamentoOrdemServico.DescricaoStatus(StatusOs.AguardandoAprovacao), acompanhamento.DescricaoStatus);
        Assert.Equal("Lucas Ferreira", acompanhamento.ClienteNome);
        Assert.Equal("lucas@example.com", acompanhamento.ClienteEmail);
        Assert.Equal("FFF2026", acompanhamento.Placa);
        Assert.Equal(331.6m, acompanhamento.ValorTotal);

        Assert.Equal(6, acompanhamento.Etapas.Count);
        Assert.Equal(SituacaoEtapa.Concluida, Etapa(acompanhamento, StatusOs.Recebida).Situacao);
        Assert.Equal(Recebida, Etapa(acompanhamento, StatusOs.Recebida).Data);
        Assert.Equal(SituacaoEtapa.Concluida, Etapa(acompanhamento, StatusOs.EmDiagnostico).Situacao);
        Assert.Equal(SituacaoEtapa.Atual, Etapa(acompanhamento, StatusOs.AguardandoAprovacao).Situacao);
        Assert.Equal(Aguardando, Etapa(acompanhamento, StatusOs.AguardandoAprovacao).Data);
        Assert.Equal(SituacaoEtapa.Pendente, Etapa(acompanhamento, StatusOs.EmExecucao).Situacao);
        Assert.Null(Etapa(acompanhamento, StatusOs.EmExecucao).Data);
        Assert.Equal(SituacaoEtapa.Pendente, Etapa(acompanhamento, StatusOs.Entregue).Situacao);
    }

    [Fact]
    public async Task MontarAsync_OrcamentoRecusado_DeveMarcarExecucaoComoNaoRealizada()
    {
        ConfigurarOs(StatusOs.Finalizada,
            Historico(1, StatusOs.Recebida, Recebida),
            Historico(2, StatusOs.EmDiagnostico, Diagnostico),
            Historico(3, StatusOs.AguardandoAprovacao, Aguardando),
            Historico(4, StatusOs.Finalizada, Aguardando.AddHours(1)));

        var acompanhamento = await _sut.MontarAsync(1);

        Assert.NotNull(acompanhamento);
        Assert.Equal(SituacaoEtapa.NaoRealizada, Etapa(acompanhamento, StatusOs.EmExecucao).Situacao);
        Assert.Equal(SituacaoEtapa.Atual, Etapa(acompanhamento, StatusOs.Finalizada).Situacao);
        Assert.Equal(TemplatesAcompanhamentoOrdemServico.DescricaoOrcamentoRecusado, acompanhamento.DescricaoStatus);
    }

    [Fact]
    public async Task MontarAsync_OrcamentoAprovadoEFinalizado_DeveUsarDescricaoPadrao()
    {
        ConfigurarOs(StatusOs.Finalizada,
            Historico(1, StatusOs.Recebida, Recebida),
            Historico(2, StatusOs.EmDiagnostico, Diagnostico),
            Historico(3, StatusOs.AguardandoAprovacao, Aguardando),
            Historico(4, StatusOs.EmExecucao, Aguardando.AddHours(1)),
            Historico(5, StatusOs.Finalizada, Aguardando.AddHours(5)));

        var acompanhamento = await _sut.MontarAsync(1);

        Assert.NotNull(acompanhamento);
        Assert.Equal(SituacaoEtapa.Concluida, Etapa(acompanhamento, StatusOs.EmExecucao).Situacao);
        Assert.Equal(TemplatesAcompanhamentoOrdemServico.DescricaoStatus(StatusOs.Finalizada), acompanhamento.DescricaoStatus);
    }

    [Fact]
    public async Task MontarAsync_OsInexistente_DeveRetornarNull()
    {
        Assert.Null(await _sut.MontarAsync(99));
    }

    [Fact]
    public async Task MontarAsync_VeiculoNaoEncontrado_DeveLancarInvalidOperationException()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 77, null, null, 0m, StatusOs.Recebida));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.MontarAsync(1));
    }

    [Fact]
    public async Task MontarAsync_ClienteNaoEncontrado_DeveLancarInvalidOperationException()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 0m, StatusOs.Recebida));
        _clienteRepositoryMock
            .Setup(r => r.ObterPorIdAsync(9, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cliente?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.MontarAsync(1));
    }
}
