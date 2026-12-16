using Moq;
using Oficina.Application.UseCases.Servicos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Tests.Application.UseCases.Servicos.ServicoTestData;

namespace Oficina.Tests.Application.UseCases.Servicos;

public class RemoverServicoUseCaseTests
{
    private readonly Mock<IServicoRepository> _repositoryMock = new();
    private readonly RemoverServicoUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public RemoverServicoUseCaseTests()
    {
        _sut = new RemoverServicoUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_ServicoExistente_DeveRemoverERetornarTrue()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(5, _ct)).ReturnsAsync(CriarEntidade());

        var removido = await _sut.ExecutarAsync(5, _ct);

        Assert.True(removido);
        _repositoryMock.Verify(r => r.RemoverAsync(5, _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_ServicoInexistente_DeveRetornarFalseENaoRemover()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Servico?)null);

        var removido = await _sut.ExecutarAsync(99, _ct);

        Assert.False(removido);
        _repositoryMock.Verify(r => r.RemoverAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
