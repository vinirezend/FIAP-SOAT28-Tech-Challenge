using Moq;
using Oficina.Application.UseCases.Clientes;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Application.Tests.UseCases.Clientes.ClienteTestData;

namespace Oficina.Application.Tests.UseCases.Clientes;

public class RemoverClienteUseCaseTests
{
    private readonly Mock<IClienteRepository> _repositoryMock = new();
    private readonly RemoverClienteUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public RemoverClienteUseCaseTests()
    {
        _sut = new RemoverClienteUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_ClienteExistente_DeveRemoverERetornarTrue()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(5, _ct)).ReturnsAsync(CriarEntidade());

        var removido = await _sut.ExecutarAsync(5, _ct);

        Assert.True(removido);
        _repositoryMock.Verify(r => r.RemoverAsync(5, _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_ClienteInexistente_DeveRetornarFalseENaoRemover()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Cliente?)null);

        var removido = await _sut.ExecutarAsync(99, _ct);

        Assert.False(removido);
        _repositoryMock.Verify(r => r.RemoverAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
