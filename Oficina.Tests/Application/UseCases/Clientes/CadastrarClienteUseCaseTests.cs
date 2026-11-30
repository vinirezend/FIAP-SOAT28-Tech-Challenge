using Moq;
using Oficina.Application.UseCases.Clientes;
using Oficina.Application.UseCases.Clientes.Dtos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Application.Tests.UseCases.Clientes.ClienteTestData;

namespace Oficina.Application.Tests.UseCases.Clientes;

public class CadastrarClienteUseCaseTests
{
    private readonly Mock<IClienteRepository> _repositoryMock = new();
    private readonly CadastrarClienteUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public CadastrarClienteUseCaseTests()
    {
        _sut = new CadastrarClienteUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_DadosValidos_DevePersistirERetornarOutput()
    {
        var input = new CadastrarClienteInput("Lucas Ferreira", Documento, Email, Telefone);
        _repositoryMock
            .Setup(r => r.AdicionarAsync(It.IsAny<Cliente>(), _ct))
            .ReturnsAsync((Cliente c, CancellationToken _) => c);

        var result = await _sut.ExecutarAsync(input, _ct);

        Assert.Equal(input.Nome, result.Nome);
        Assert.Equal(input.Documento, result.Documento);
        Assert.Equal(input.Email, result.Email);
        Assert.Equal(input.Telefone, result.Telefone);
        Assert.False(string.IsNullOrWhiteSpace(result.TipoDocumento));

        _repositoryMock.Verify(r => r.AdicionarAsync(
            It.Is<Cliente>(c => c.Nome == input.Nome && c.Documento.Numero == input.Documento),
            _ct), Times.Once);
    }

    [Theory]
    [InlineData("123", Email, Telefone)]              // documento inválido
    [InlineData(Documento, "email-invalido", Telefone)] // e-mail inválido
    [InlineData(Documento, Email, "abc")]             // telefone inválido
    public async Task ExecutarAsync_ValueObjectInvalido_DeveLancarExcecaoENaoPersistir(
        string documento, string email, string telefone)
    {
        var input = new CadastrarClienteInput("Lucas Ferreira", documento, email, telefone);

        await Assert.ThrowsAnyAsync<Exception>(() => _sut.ExecutarAsync(input, _ct));

        _repositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
