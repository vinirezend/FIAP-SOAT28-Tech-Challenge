using Moq;
using Oficina.Application.UseCases.Colaboradores;
using Oficina.Application.UseCases.Colaboradores.Dtos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Application.Tests.UseCases.Colaboradores.ColaboradorTestData;

namespace Oficina.Application.Tests.UseCases.Colaboradores;

public class CadastrarColaboradorUseCaseTests
{
    private readonly Mock<IColaboradorRepository> _repositoryMock = new();
    private readonly CadastrarColaboradorUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public CadastrarColaboradorUseCaseTests()
    {
        _sut = new CadastrarColaboradorUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_DadosValidos_DevePersistirERetornarOutput()
    {
        _repositoryMock.Setup(r => r.AdicionarAsync(It.IsAny<Colaborador>(), _ct))
            .ReturnsAsync((Colaborador c, CancellationToken _) => c);
        var input = new CadastrarColaboradorInput("Carlos Souza", CpfValido, EmailValido, IdDepartamentoValido, default);

        var result = await _sut.ExecutarAsync(input, _ct);

        Assert.Equal(input.Nome, result.Nome);
        Assert.Equal(input.Cpf, result.Cpf);
        Assert.Equal(input.Email, result.Email);
        Assert.Equal(input.IdDepartamento, result.IdDepartamento);
        Assert.Equal(input.IdUsuario, result.IdUsuario);
        _repositoryMock.Verify(r => r.AdicionarAsync(
            It.Is<Colaborador>(c => c.Nome == input.Nome && c.Cpf.Numero == input.Cpf),
            _ct), Times.Once);
    }

    [Theory]
    [InlineData("abc", EmailValido)]
    [InlineData(CpfValido, "email-invalido")]
    public async Task ExecutarAsync_ValueObjectInvalido_DeveLancarExcecaoENaoPersistir(string cpf, string email)
    {
        var input = new CadastrarColaboradorInput("Carlos Souza", cpf, email, IdDepartamentoValido, default);

        await Assert.ThrowsAnyAsync<Exception>(() => _sut.ExecutarAsync(input, _ct));

        _repositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Colaborador>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
