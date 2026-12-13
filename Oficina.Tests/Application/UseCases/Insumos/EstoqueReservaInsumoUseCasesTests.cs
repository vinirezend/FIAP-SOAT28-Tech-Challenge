using Moq;
using Oficina.Application.Exceptions;
using Oficina.Application.UseCases.Insumos;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Tests.Application.UseCases.Insumos.InsumoTestData;

namespace Oficina.Tests.Application.UseCases.Insumos;

/// <summary>
/// Casos de uso de ajuste de estoque e reserva. O repositório já devolve o insumo atualizado
/// (RETURNING da própria query de UPDATE), então cada caso de uso só repassa a chamada e mapeia o resultado.
/// </summary>
public class EstoqueReservaInsumoUseCasesTests
{
    private readonly Mock<IInsumoRepository> _repositoryMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    #region AdicionarEstoqueInsumoUseCase

    [Fact]
    public async Task AdicionarEstoque_DeveRepassarERetornarOutputMapeado()
    {
        var entidade = CriarEntidade();
        _repositoryMock.Setup(r => r.AdicionarEstoqueAsync(1, 5, _ct)).ReturnsAsync(entidade);
        var sut = new AdicionarEstoqueInsumoUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(1, 5, _ct);

        Assert.Equal(entidade.Nome, result.Nome);
        Assert.Equal(entidade.QuantidadeEstoque, result.QuantidadeEstoque);
        _repositoryMock.Verify(r => r.AdicionarEstoqueAsync(1, 5, _ct), Times.Once);
    }

    [Fact]
    public async Task AdicionarEstoque_InsumoNaoLocalizado_DevePropagarExcecaoDoRepositorio()
    {
        _repositoryMock.Setup(r => r.AdicionarEstoqueAsync(99, 5, _ct))
            .ThrowsAsync(new BusinessException("Insumo não localizado."));
        var sut = new AdicionarEstoqueInsumoUseCase(_repositoryMock.Object);

        await Assert.ThrowsAsync<BusinessException>(() => sut.ExecutarAsync(99, 5, _ct));
    }

    #endregion

    #region RetirarEstoqueInsumoUseCase

    [Fact]
    public async Task RetirarEstoque_DeveRepassarERetornarOutputMapeado()
    {
        var entidade = CriarEntidade();
        _repositoryMock.Setup(r => r.RetirarEstoqueAsync(1, 3, _ct)).ReturnsAsync(entidade);
        var sut = new RetirarEstoqueInsumoUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(1, 3, _ct);

        Assert.Equal(entidade.Nome, result.Nome);
        _repositoryMock.Verify(r => r.RetirarEstoqueAsync(1, 3, _ct), Times.Once);
    }

    [Fact]
    public async Task RetirarEstoque_QuantidadeInsuficiente_DevePropagarExcecaoDoRepositorio()
    {
        _repositoryMock.Setup(r => r.RetirarEstoqueAsync(1, 999, _ct))
            .ThrowsAsync(new BusinessException("Insumo não localizado ou quantidade disponível insuficiente em estoque."));
        var sut = new RetirarEstoqueInsumoUseCase(_repositoryMock.Object);

        await Assert.ThrowsAsync<BusinessException>(() => sut.ExecutarAsync(1, 999, _ct));
    }

    #endregion

    #region AdicionarReservaInsumoUseCase

    [Fact]
    public async Task AdicionarReserva_DeveRepassarERetornarOutputMapeado()
    {
        var entidade = CriarEntidade();
        _repositoryMock.Setup(r => r.AdicionarReservaAsync(1, 2, _ct)).ReturnsAsync(entidade);
        var sut = new AdicionarReservaInsumoUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(1, 2, _ct);

        Assert.Equal(entidade.Nome, result.Nome);
        _repositoryMock.Verify(r => r.AdicionarReservaAsync(1, 2, _ct), Times.Once);
    }

    #endregion

    #region RetirarReservaInsumoUseCase

    [Fact]
    public async Task RetirarReserva_DeveRepassarERetornarOutputMapeado()
    {
        var entidade = CriarEntidade();
        _repositoryMock.Setup(r => r.RetirarReservaAsync(1, 1, _ct)).ReturnsAsync(entidade);
        var sut = new RetirarReservaInsumoUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(1, 1, _ct);

        Assert.Equal(entidade.Nome, result.Nome);
        _repositoryMock.Verify(r => r.RetirarReservaAsync(1, 1, _ct), Times.Once);
    }

    #endregion
}
