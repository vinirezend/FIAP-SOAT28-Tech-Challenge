using Moq;
using Oficina.Application.UseCases.Colaboradores;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Application.Tests.UseCases.Colaboradores.ColaboradorTestData;

namespace Oficina.Application.Tests.UseCases.Colaboradores;

public class RemoverColaboradorUseCaseTests
{
    private readonly Mock<IColaboradorRepository> _repositoryMock = new();
    private readonly RemoverColaboradorUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public RemoverColaboradorUseCaseTests()
    {
        _sut = new RemoverColaboradorUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_ColaboradorExistente_DeveRemoverERetornarTrue()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(CriarEntidade());

        var result = await _sut.ExecutarAsync(1, _ct);

        Assert.True(result);
        _repositoryMock.Verify(r => r.RemoverAsync(1, _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_ColaboradorInexistente_DeveRetornarFalseENaoRemover()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Colaborador?)null);

        var result = await _sut.ExecutarAsync(99, _ct);

        Assert.False(result);
        _repositoryMock.Verify(r => r.RemoverAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecutarAsync_ComRegistrosVinculados_DevePropagarExcecao()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(CriarEntidade());
        _repositoryMock.Setup(r => r.RemoverAsync(1, _ct)).ThrowsAsync(new InvalidOperationException());

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecutarAsync(1, _ct));
    }
}
