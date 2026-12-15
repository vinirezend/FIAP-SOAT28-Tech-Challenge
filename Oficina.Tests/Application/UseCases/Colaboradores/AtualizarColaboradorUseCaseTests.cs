using Moq;
using Oficina.Application.UseCases.Colaboradores;
using Oficina.Application.UseCases.Colaboradores.Dtos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Application.Tests.UseCases.Colaboradores.ColaboradorTestData;

namespace Oficina.Application.Tests.UseCases.Colaboradores;

public class AtualizarColaboradorUseCaseTests
{
    private readonly Mock<IColaboradorRepository> _repositoryMock = new();
    private readonly AtualizarColaboradorUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public AtualizarColaboradorUseCaseTests()
    {
        _sut = new AtualizarColaboradorUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_ColaboradorExistente_DeveAtualizarPersistirERetornarOutput()
    {
        var entidade = CriarEntidade("Nome Antigo");
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(entidade);
        var input = new AtualizarColaboradorInput(1, "Nome Novo", "novo@oficina.com", 3, default, false);

        var result = await _sut.ExecutarAsync(input, _ct);

        Assert.NotNull(result);
        Assert.Equal(input.Nome, result!.Nome);
        Assert.Equal(input.Email, result.Email);
        Assert.Equal(input.IdDepartamento, result.IdDepartamento);
        Assert.Equal(input.IdUsuario, result.IdUsuario);
        Assert.False(result.Ativo);
        Assert.Equal(CpfValido, result.Cpf);
        _repositoryMock.Verify(r => r.AtualizarAsync(entidade, _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_ColaboradorInexistente_DeveRetornarNullENaoAtualizar()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Colaborador?)null);
        var input = new AtualizarColaboradorInput(99, "Nome", EmailValido, IdDepartamentoValido, default, true);

        var result = await _sut.ExecutarAsync(input, _ct);

        Assert.Null(result);
        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Colaborador>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecutarAsync_EmailInvalido_DeveLancarExcecaoENaoAtualizar()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(CriarEntidade());
        var input = new AtualizarColaboradorInput(1, "Nome", "email-invalido", IdDepartamentoValido, default, true);

        await Assert.ThrowsAnyAsync<Exception>(() => _sut.ExecutarAsync(input, _ct));

        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Colaborador>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
