using Moq;
using Oficina.Application.UseCases.Clientes;
using Oficina.Application.UseCases.Clientes.Dtos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Application.Tests.UseCases.Clientes.ClienteTestData;

namespace Oficina.Application.Tests.UseCases.Clientes;

public class AtualizarClienteUseCaseTests
{
    private readonly Mock<IClienteRepository> _repositoryMock = new();
    private readonly AtualizarClienteUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public AtualizarClienteUseCaseTests()
    {
        _sut = new AtualizarClienteUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_ClienteExistente_DeveAtualizarPersistirERetornarOutput()
    {
        var entidade = CriarEntidade("Nome Antigo");
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(entidade);

        var result = await _sut.ExecutarAsync(new AtualizarClienteInput(1, "Nome Novo", "novo@email.com", "11912345678"), _ct);

        Assert.NotNull(result);
        Assert.Equal("Nome Novo", result!.Nome);
        Assert.Equal("novo@email.com", result.Email);
        Assert.Equal("11912345678", result.Telefone);
        _repositoryMock.Verify(r => r.AtualizarAsync(entidade, _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_ClienteInexistente_DeveRetornarNullENaoAtualizar()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Cliente?)null);

        var result = await _sut.ExecutarAsync(new AtualizarClienteInput(99, "Nome", Email, Telefone), _ct);

        Assert.Null(result);
        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("email-invalido", Telefone)]
    [InlineData(Email, "abc")]
    public async Task ExecutarAsync_ValueObjectInvalido_DeveLancarExcecaoENaoAtualizar(string email, string telefone)
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(CriarEntidade());

        await Assert.ThrowsAnyAsync<Exception>(() => _sut.ExecutarAsync(new AtualizarClienteInput(1, "Nome", email, telefone), _ct));

        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
