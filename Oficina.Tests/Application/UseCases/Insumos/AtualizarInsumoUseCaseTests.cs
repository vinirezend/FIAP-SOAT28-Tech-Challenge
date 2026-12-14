using Moq;
using Oficina.Application.UseCases.Insumos;
using Oficina.Application.UseCases.Insumos.Dtos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Tests.Application.UseCases.Insumos.InsumoTestData;

namespace Oficina.Tests.Application.UseCases.Insumos;

public class AtualizarInsumoUseCaseTests
{
    private readonly Mock<IInsumoRepository> _repositoryMock = new();
    private readonly AtualizarInsumoUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public AtualizarInsumoUseCaseTests()
    {
        _sut = new AtualizarInsumoUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_InsumoExistente_DeveAtualizarPersistirERetornarOutput()
    {
        var entidade = CriarEntidade("Nome Antigo");
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(entidade);
        var input = new AtualizarInsumoInput(1, "Nome Novo", "Desc Nova", 60m, false, 20, 5);

        var result = await _sut.ExecutarAsync(input, _ct);

        Assert.NotNull(result);
        Assert.Equal("Nome Novo", result!.Nome);
        Assert.Equal("Desc Nova", result.Descricao);
        Assert.Equal(60m, result.ValorUnitario);
        Assert.False(result.Ativo);
        Assert.Equal(20, result.QuantidadeEstoque);
        Assert.Equal(5, result.QuantidadeReservada);
        _repositoryMock.Verify(r => r.AtualizarAsync(entidade, _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_InsumoInexistente_DeveRetornarNullENaoAtualizar()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Insumo?)null);
        var input = new AtualizarInsumoInput(99, Nome, Descricao, ValorUnitario, true, QuantidadeEstoque, 0);

        var result = await _sut.ExecutarAsync(input, _ct);

        Assert.Null(result);
        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Insumo>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecutarAsync_ValorUnitarioInvalido_DeveLancarExcecaoENaoAtualizar()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(CriarEntidade());
        var input = new AtualizarInsumoInput(1, Nome, Descricao, ValorUnitarioInvalido, true, QuantidadeEstoque, 0);

        await Assert.ThrowsAnyAsync<Exception>(() => _sut.ExecutarAsync(input, _ct));

        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Insumo>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
