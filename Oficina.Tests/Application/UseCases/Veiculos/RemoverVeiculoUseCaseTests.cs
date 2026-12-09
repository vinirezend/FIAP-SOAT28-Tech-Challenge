using Moq;
using Oficina.Application.UseCases.Veiculos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Application.Tests.UseCases.Veiculos.VeiculoTestData;

namespace Oficina.Application.Tests.UseCases.Veiculos;

public class RemoverVeiculoUseCaseTests
{
    private readonly Mock<IVeiculoRepository> _repositoryMock = new();
    private readonly RemoverVeiculoUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public RemoverVeiculoUseCaseTests()
    {
        _sut = new RemoverVeiculoUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_VeiculoExistente_DeveRemoverERetornarTrue()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(5, _ct)).ReturnsAsync(CriarEntidade());

        var removido = await _sut.ExecutarAsync(5, _ct);

        Assert.True(removido);
        _repositoryMock.Verify(r => r.RemoverAsync(5, _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_VeiculoInexistente_DeveRetornarFalseENaoRemover()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Veiculo?)null);

        var removido = await _sut.ExecutarAsync(99, _ct);

        Assert.False(removido);
        _repositoryMock.Verify(r => r.RemoverAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
