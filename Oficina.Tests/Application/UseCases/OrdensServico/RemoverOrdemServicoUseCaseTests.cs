using Moq;
using Oficina.Application.UseCases.OrdensServico;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Tests.Application.UseCases.OrdensServico;

public class RemoverOrdemServicoUseCaseTests
{
    private readonly Mock<IOrdemServicoRepository> _ordemServicoRepositoryMock = new();
    private readonly Mock<IInsumoRepository> _insumoRepositoryMock = new();
    private readonly RemoverOrdemServicoUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public RemoverOrdemServicoUseCaseTests()
    {
        _sut = new RemoverOrdemServicoUseCase(_ordemServicoRepositoryMock.Object, _insumoRepositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_OsRecebida_DeveLiberarReservasERemover()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, _ct))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 0m, StatusOs.Recebida));
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterInsumosAsync(1, _ct))
            .ReturnsAsync([OrdemServicoInsumo.Reconstituir(5, 1, 7, 4, 10m)]);

        var resultado = await _sut.ExecutarAsync(1, _ct);

        Assert.True(resultado);
        _insumoRepositoryMock.Verify(r => r.RetirarReservaAsync(7, 4, _ct), Times.Once);
        _ordemServicoRepositoryMock.Verify(r => r.RemoverAsync(1, _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_OsInexistente_DeveRetornarFalse()
    {
        _ordemServicoRepositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((OrdemServico?)null);

        Assert.False(await _sut.ExecutarAsync(99, _ct));
        _ordemServicoRepositoryMock.Verify(r => r.RemoverAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecutarAsync_StatusNaoPermiteRemocao_DeveLancarInvalidOperationException()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, _ct))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 0m, StatusOs.EmExecucao));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecutarAsync(1, _ct));
        _ordemServicoRepositoryMock.Verify(r => r.RemoverAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
