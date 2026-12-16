using Moq;
using Oficina.Application.UseCases.Servicos;
using Oficina.Application.UseCases.Servicos.Dtos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Tests.Application.UseCases.Servicos.ServicoTestData;

namespace Oficina.Tests.Application.UseCases.Servicos;

public class AtualizarServicoUseCaseTests
{
    private readonly Mock<IServicoRepository> _repositoryMock = new();
    private readonly AtualizarServicoUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public AtualizarServicoUseCaseTests()
    {
        _sut = new AtualizarServicoUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_ServicoExistente_DeveAtualizarPersistirERetornarOutput()
    {
        var entidade = CriarEntidade("Nome Antigo");
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(entidade);
        var input = new AtualizarServicoInput(1, "Nome Novo", "Desc Nova", 200m, false);

        var result = await _sut.ExecutarAsync(input, _ct);

        Assert.NotNull(result);
        Assert.Equal("Nome Novo", result!.Nome);
        Assert.Equal("Desc Nova", result.Descricao);
        Assert.Equal(200m, result.ValorEstipulado);
        Assert.False(result.Ativo);
        _repositoryMock.Verify(r => r.AtualizarAsync(entidade, _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_ServicoInexistente_DeveRetornarNullENaoAtualizar()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Servico?)null);
        var input = new AtualizarServicoInput(99, Nome, Descricao, ValorEstipulado, true);

        var result = await _sut.ExecutarAsync(input, _ct);

        Assert.Null(result);
        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Servico>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecutarAsync_ValorEstipuladoInvalido_DeveLancarExcecaoENaoAtualizar()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(CriarEntidade());
        var input = new AtualizarServicoInput(1, Nome, Descricao, ValorEstipuladoInvalido, true);

        await Assert.ThrowsAnyAsync<Exception>(() => _sut.ExecutarAsync(input, _ct));

        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Servico>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
