using Moq;
using Oficina.Application.UseCases.Orcamentos;
using Oficina.Application.UseCases.Orcamentos.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Tests.Application.UseCases.Orcamentos;

/// <summary>
/// Casos de uso de aprovar e recusar o orçamento. Quem assina a mudança no histórico é simulado:
/// a regra em si é coberta por <see cref="ColaboradorResponsavelOrcamentoTests"/>.
/// </summary>
public class OrcamentoRespostaUseCasesTests
{
    private const int IdColaboradorAprovacao = 4;
    private static readonly DateTimeOffset Agora = new(2026, 10, 29, 15, 30, 0, TimeSpan.Zero);

    private readonly Mock<IOrdemServicoRepository> _ordemServicoRepositoryMock = new();
    private readonly Mock<IInsumoRepository> _insumoRepositoryMock = new();
    private readonly Mock<IColaboradorResponsavelOrcamento> _colaboradorResponsavelMock = new();
    private readonly Mock<TimeProvider> _timeProviderMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public OrcamentoRespostaUseCasesTests()
    {
        _timeProviderMock.Setup(t => t.GetUtcNow()).Returns(Agora);
        _colaboradorResponsavelMock.Setup(c => c.ObterAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(IdColaboradorAprovacao);
    }

    private void ConfigurarOs(StatusOs? status) =>
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 331.6m, status));

    #region AprovarOrcamentoUseCase

    private AprovarOrcamentoUseCase CriarAprovar() =>
        new(_ordemServicoRepositoryMock.Object, _colaboradorResponsavelMock.Object, _timeProviderMock.Object);

    [Fact]
    public async Task Aprovar_AguardandoAprovacao_DeveGravarEmExecucaoEmNomeDoColaboradorResponsavel()
    {
        ConfigurarOs(StatusOs.AguardandoAprovacao);

        var resultado = await CriarAprovar().ExecutarAsync(1, _ct);

        Assert.NotNull(resultado);
        Assert.Equal(StatusOs.EmExecucao, resultado.Status);
        Assert.Equal(Agora.DateTime, resultado.DataInicio);
        _ordemServicoRepositoryMock.Verify(r => r.AlterarStatusAsync(
            It.Is<OrdemServico>(os => os.Status == StatusOs.EmExecucao),
            IdColaboradorAprovacao,
            Agora.DateTime, _ct), Times.Once);
    }

    [Fact]
    public async Task Aprovar_ForaDeAguardandoAprovacao_DeveLancarExcecaoSemGravar()
    {
        ConfigurarOs(StatusOs.EmExecucao);

        await Assert.ThrowsAsync<InvalidOperationException>(() => CriarAprovar().ExecutarAsync(1, _ct));
        _ordemServicoRepositoryMock.Verify(r => r.AlterarStatusAsync(It.IsAny<OrdemServico>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Aprovar_OsInexistente_DeveRetornarNull()
    {
        Assert.Null(await CriarAprovar().ExecutarAsync(99, _ct));
    }

    #endregion

    #region RecusarOrcamentoUseCase

    private RecusarOrcamentoUseCase CriarRecusar() =>
        new(_ordemServicoRepositoryMock.Object, _insumoRepositoryMock.Object, _colaboradorResponsavelMock.Object, _timeProviderMock.Object);

    [Fact]
    public async Task Recusar_AguardandoAprovacao_DeveLiberarReservasEFinalizarOs()
    {
        ConfigurarOs(StatusOs.AguardandoAprovacao);
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterInsumosAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync([OrdemServicoInsumo.Reconstituir(11, 1, 7, 4, 42.9m)]);

        var resultado = await CriarRecusar().ExecutarAsync(1, _ct);

        Assert.NotNull(resultado);
        Assert.Equal(StatusOs.Finalizada, resultado.Status);
        Assert.Equal(Agora.DateTime, resultado.DataFim);
        _insumoRepositoryMock.Verify(r => r.RetirarReservaAsync(7, 4, It.IsAny<CancellationToken>()), Times.Once);
        _ordemServicoRepositoryMock.Verify(r => r.AlterarStatusAsync(
            It.Is<OrdemServico>(os => os.Status == StatusOs.Finalizada),
            IdColaboradorAprovacao,
            Agora.DateTime, _ct), Times.Once);
    }

    [Fact]
    public async Task Recusar_ForaDeAguardandoAprovacao_DeveLancarExcecaoSemLiberarReservasNemGravar()
    {
        ConfigurarOs(StatusOs.EmExecucao);

        await Assert.ThrowsAsync<InvalidOperationException>(() => CriarRecusar().ExecutarAsync(1, _ct));
        _insumoRepositoryMock.Verify(r => r.RetirarReservaAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        _ordemServicoRepositoryMock.Verify(r => r.AlterarStatusAsync(It.IsAny<OrdemServico>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Recusar_OsInexistente_DeveRetornarNull()
    {
        Assert.Null(await CriarRecusar().ExecutarAsync(99, _ct));
    }

    #endregion
}
