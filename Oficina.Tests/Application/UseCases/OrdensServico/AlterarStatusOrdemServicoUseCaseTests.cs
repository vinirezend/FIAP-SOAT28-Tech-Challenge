using Microsoft.Extensions.Logging;
using Moq;
using Oficina.Application.Interfaces.Resources;
using Oficina.Application.UseCases.Orcamentos.Dtos;
using Oficina.Application.UseCases.Orcamentos.Interfaces;
using Oficina.Application.UseCases.OrdensServico;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Tests.Application.UseCases.OrdensServico;

/// <summary>
/// O use case mais delicado: congela preços ao entrar em Aguardando aprovação e dispara o envio
/// automático do orçamento via IMontadorOrcamento/INotificadorCliente (sem depender de nenhum
/// service antigo). Uma falha no envio não pode impedir a resposta nem propagar exceção.
/// </summary>
public class AlterarStatusOrdemServicoUseCaseTests
{
    private static readonly DateTimeOffset Agora = new(2026, 1, 15, 10, 0, 0, TimeSpan.Zero);
    private const int IdColaborador = 9;

    private readonly Mock<IOrdemServicoRepository> _ordemServicoRepositoryMock = new();
    private readonly Mock<IServicoRepository> _servicoRepositoryMock = new();
    private readonly Mock<IInsumoRepository> _insumoRepositoryMock = new();
    private readonly Mock<ICurrentUser> _currentUserMock = new();
    private readonly Mock<TimeProvider> _timeProviderMock = new();
    private readonly Mock<IMontadorOrcamento> _montadorOrcamentoMock = new();
    private readonly Mock<INotificadorCliente> _notificadorClienteMock = new();
    private readonly AlterarStatusOrdemServicoUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public AlterarStatusOrdemServicoUseCaseTests()
    {
        _timeProviderMock.Setup(t => t.GetUtcNow()).Returns(Agora);
        _currentUserMock.Setup(c => c.IdColaborador).Returns(IdColaborador);

        _sut = new AlterarStatusOrdemServicoUseCase(
            _ordemServicoRepositoryMock.Object,
            _servicoRepositoryMock.Object,
            _insumoRepositoryMock.Object,
            _currentUserMock.Object,
            _timeProviderMock.Object,
            _montadorOrcamentoMock.Object,
            _notificadorClienteMock.Object,
            new Mock<ILogger<AlterarStatusOrdemServicoUseCase>>().Object);
    }

    private void ConfigurarOs(StatusOs? status) =>
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 0m, status));

    [Fact]
    public async Task ExecutarAsync_TransicaoSimples_DeveAvancarStatusSemEnviarOrcamento()
    {
        ConfigurarOs(StatusOs.Recebida);

        var resultado = await _sut.ExecutarAsync(1, (int)StatusOs.EmDiagnostico, _ct);

        Assert.NotNull(resultado);
        Assert.Equal(StatusOs.EmDiagnostico, resultado.Status);
        _ordemServicoRepositoryMock.Verify(r => r.AlterarStatusAsync(
            It.Is<OrdemServico>(os => os.Status == StatusOs.EmDiagnostico),
            IdColaborador, Agora.DateTime, _ct), Times.Once);
        _montadorOrcamentoMock.Verify(m => m.MontarAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecutarAsync_EntrandoEmAguardandoAprovacao_DeveCongelarPrecosEEnviarOrcamento()
    {
        ConfigurarOs(StatusOs.EmDiagnostico);
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterServicosAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync([OrdemServicoServico.Reconstituir(10, 1, 5, 2, 80m)]);
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterInsumosAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync([OrdemServicoInsumo.Reconstituir(11, 1, 7, 4, 42.9m)]);
        _servicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Servico.Reconstituir(5, "Troca de óleo", "Descrição", 90m, true));
        _insumoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Insumo.Reconstituir(7, "Óleo", "Descrição", 45m, true, 40, 4));

        var orcamento = new OrcamentoOutput { IdOs = 1, ClienteEmail = "cliente@teste.com" };
        _montadorOrcamentoMock.Setup(m => m.MontarAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(orcamento);

        var resultado = await _sut.ExecutarAsync(1, (int)StatusOs.AguardandoAprovacao, _ct);

        Assert.NotNull(resultado);
        Assert.Equal(360m, resultado.Valor); // 2*90 (serviço) + 4*45 (insumo)
        _ordemServicoRepositoryMock.Verify(r => r.AtualizarQuantidadeServicoAsync(It.Is<OrdemServicoServico>(s => s.ValorCobrado == 90m), It.IsAny<CancellationToken>()), Times.Once);
        _ordemServicoRepositoryMock.Verify(r => r.AtualizarQuantidadeInsumoAsync(It.Is<OrdemServicoInsumo>(i => i.ValorCobrado == 45m), It.IsAny<CancellationToken>()), Times.Once);
        _notificadorClienteMock.Verify(n => n.EnviarOrcamentoAsync(orcamento, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_FalhaAoMontarOrcamento_NaoDeveLancarEDeveManterStatusGravado()
    {
        ConfigurarOs(StatusOs.EmDiagnostico);
        _ordemServicoRepositoryMock.Setup(r => r.ObterServicosAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _ordemServicoRepositoryMock.Setup(r => r.ObterInsumosAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _montadorOrcamentoMock
            .Setup(m => m.MontarAsync(1, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Veículo da OS não encontrado."));

        var resultado = await _sut.ExecutarAsync(1, (int)StatusOs.AguardandoAprovacao, _ct);

        Assert.NotNull(resultado);
        Assert.Equal(StatusOs.AguardandoAprovacao, resultado.Status);
        _notificadorClienteMock.Verify(n => n.EnviarOrcamentoAsync(It.IsAny<OrcamentoOutput>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecutarAsync_ClienteSemEmail_NaoDeveEnviarOrcamentoNemLancar()
    {
        ConfigurarOs(StatusOs.EmDiagnostico);
        _ordemServicoRepositoryMock.Setup(r => r.ObterServicosAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _ordemServicoRepositoryMock.Setup(r => r.ObterInsumosAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _montadorOrcamentoMock
            .Setup(m => m.MontarAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new OrcamentoOutput { IdOs = 1, ClienteEmail = "" });

        var resultado = await _sut.ExecutarAsync(1, (int)StatusOs.AguardandoAprovacao, _ct);

        Assert.NotNull(resultado);
        _notificadorClienteMock.Verify(n => n.EnviarOrcamentoAsync(It.IsAny<OrcamentoOutput>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecutarAsync_ServicoInativoAoDefinirValorFinal_DeveLancarInvalidOperationExceptionSemGravarStatus()
    {
        ConfigurarOs(StatusOs.EmDiagnostico);
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterServicosAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync([OrdemServicoServico.Reconstituir(10, 1, 5, 2, 80m)]);
        _servicoRepositoryMock.Setup(r => r.ObterPorIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync((Servico?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecutarAsync(1, (int)StatusOs.AguardandoAprovacao, _ct));
        _ordemServicoRepositoryMock.Verify(r => r.AlterarStatusAsync(It.IsAny<OrdemServico>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecutarAsync_OsInexistente_DeveRetornarNull()
    {
        _ordemServicoRepositoryMock.Setup(r => r.ObterPorIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((OrdemServico?)null);

        Assert.Null(await _sut.ExecutarAsync(99, (int)StatusOs.EmDiagnostico, _ct));
    }

    [Fact]
    public async Task ExecutarAsync_SemColaboradorVinculado_DeveLancarInvalidOperationExceptionSemConsultarOs()
    {
        _currentUserMock.Setup(c => c.IdColaborador).Returns((int?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecutarAsync(1, (int)StatusOs.EmDiagnostico, _ct));
        _ordemServicoRepositoryMock.Verify(r => r.ObterPorIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecutarAsync_TransicaoInvalida_DeveLancarInvalidOperationException()
    {
        ConfigurarOs(StatusOs.Recebida);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecutarAsync(1, (int)StatusOs.EmExecucao, _ct));
    }
}
