using Moq;
using Oficina.Application.UseCases.Insumos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Tests.Application.UseCases.Insumos.InsumoTestData;

namespace Oficina.Tests.Application.UseCases.Insumos;

public class RemoverInsumoUseCaseTests
{
    private readonly Mock<IInsumoRepository> _repositoryMock = new();
    private readonly RemoverInsumoUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public RemoverInsumoUseCaseTests()
    {
        _sut = new RemoverInsumoUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_InsumoExistente_DeveRemoverERetornarTrue()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(5, _ct)).ReturnsAsync(CriarEntidade());

        var removido = await _sut.ExecutarAsync(5, _ct);

        Assert.True(removido);
        _repositoryMock.Verify(r => r.RemoverAsync(5, _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_InsumoInexistente_DeveRetornarFalseENaoRemover()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Insumo?)null);

        var removido = await _sut.ExecutarAsync(99, _ct);

        Assert.False(removido);
        _repositoryMock.Verify(r => r.RemoverAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
