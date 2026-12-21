using Moq;
using Oficina.Application.UseCases.OrdensServico;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Tests.Application.UseCases.OrdensServico;

/// <summary>
/// Sub-recurso Insumos da OS: listar, adicionar, remover e alterar quantidade, com reserva de estoque.
/// </summary>
public class OrdemServicoInsumoUseCasesTests
{
    private readonly Mock<IOrdemServicoRepository> _ordemServicoRepositoryMock = new();
    private readonly Mock<IInsumoRepository> _insumoRepositoryMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    private void ConfigurarOs(int idOs, StatusOs? status) =>
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(idOs, It.IsAny<CancellationToken>()))
            .ReturnsAsync(OrdemServico.Reconstituir(idOs, 3, null, null, 0m, status));

    #region ListarInsumosDaOrdemServicoUseCase

    [Fact]
    public async Task Listar_OsExistente_DeveRetornarItensMapeados()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterInsumosAsync(10, _ct))
            .ReturnsAsync([OrdemServicoInsumo.Reconstituir(1, 10, 7, 4, 20m)]);

        var resultado = await new ListarInsumosDaOrdemServicoUseCase(_ordemServicoRepositoryMock.Object).ExecutarAsync(10, _ct);

        Assert.NotNull(resultado);
        var item = Assert.Single(resultado);
        Assert.Equal(80m, item.ValorTotal);
    }

    [Fact]
    public async Task Listar_OsInexistente_DeveRetornarNull()
    {
        _ordemServicoRepositoryMock.Setup(r => r.ObterPorIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((OrdemServico?)null);

        Assert.Null(await new ListarInsumosDaOrdemServicoUseCase(_ordemServicoRepositoryMock.Object).ExecutarAsync(99, _ct));
    }

    #endregion

    #region AdicionarInsumoNaOrdemServicoUseCase

    private AdicionarInsumoNaOrdemServicoUseCase CriarAdicionar() => new(_ordemServicoRepositoryMock.Object, _insumoRepositoryMock.Object);

    [Fact]
    public async Task Adicionar_InsumoAtivo_DeveReservarEIncluirComValorUnitario()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _insumoRepositoryMock.Setup(r => r.ObterPorIdAsync(7, _ct)).ReturnsAsync(Insumo.Reconstituir(7, "Óleo", "Descrição", 20m, true, 40, 0));
        _ordemServicoRepositoryMock
            .Setup(r => r.AdicionarInsumoAsync(It.IsAny<OrdemServicoInsumo>(), _ct))
            .ReturnsAsync((OrdemServicoInsumo item, CancellationToken _) => item);

        var resultado = await CriarAdicionar().ExecutarAsync(10, 7, 4, _ct);

        Assert.NotNull(resultado);
        Assert.Equal(20m, resultado.ValorCobrado);
        Assert.Equal(4, resultado.Quantidade);
        _insumoRepositoryMock.Verify(r => r.AdicionarReservaAsync(7, 4, _ct), Times.Once);
    }

    [Fact]
    public async Task Adicionar_OsInexistente_DeveRetornarNullSemReservar()
    {
        _ordemServicoRepositoryMock.Setup(r => r.ObterPorIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((OrdemServico?)null);

        Assert.Null(await CriarAdicionar().ExecutarAsync(99, 7, 4, _ct));
        _insumoRepositoryMock.Verify(r => r.AdicionarReservaAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Adicionar_InsumoInativo_DeveLancarInvalidOperationExceptionSemReservar()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _insumoRepositoryMock.Setup(r => r.ObterPorIdAsync(7, _ct)).ReturnsAsync(Insumo.Reconstituir(7, "Óleo", "Descrição", 20m, false, 40, 0));

        await Assert.ThrowsAsync<InvalidOperationException>(() => CriarAdicionar().ExecutarAsync(10, 7, 4, _ct));
        _insumoRepositoryMock.Verify(r => r.AdicionarReservaAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region RemoverInsumoDaOrdemServicoUseCase

    [Fact]
    public async Task Remover_ItemExistente_DeveLiberarReservaERemover()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterInsumosAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync([OrdemServicoInsumo.Reconstituir(1, 10, 7, 4, 20m)]);

        var resultado = await new RemoverInsumoDaOrdemServicoUseCase(_ordemServicoRepositoryMock.Object, _insumoRepositoryMock.Object).ExecutarAsync(10, 1, _ct);

        Assert.True(resultado);
        _insumoRepositoryMock.Verify(r => r.RetirarReservaAsync(7, 4, _ct), Times.Once);
        _ordemServicoRepositoryMock.Verify(r => r.RemoverInsumoAsync(It.Is<OrdemServicoInsumo>(i => i.IdOsInsumo == 1), _ct), Times.Once);
    }

    [Fact]
    public async Task Remover_ItemInexistente_DeveRetornarFalseSemLiberarReserva()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _ordemServicoRepositoryMock.Setup(r => r.ObterInsumosAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync([]);

        Assert.False(await new RemoverInsumoDaOrdemServicoUseCase(_ordemServicoRepositoryMock.Object, _insumoRepositoryMock.Object).ExecutarAsync(10, 99, _ct));
        _insumoRepositoryMock.Verify(r => r.RetirarReservaAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region AlterarQuantidadeInsumoDaOrdemServicoUseCase

    private AlterarQuantidadeInsumoDaOrdemServicoUseCase CriarAlterarQuantidade() => new(_ordemServicoRepositoryMock.Object, _insumoRepositoryMock.Object);

    [Fact]
    public async Task AlterarQuantidade_AumentoDeQuantidade_DeveReservarADiferenca()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterInsumosAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync([OrdemServicoInsumo.Reconstituir(1, 10, 7, 4, 20m)]);
        _insumoRepositoryMock.Setup(r => r.ObterPorIdAsync(7, _ct)).ReturnsAsync(Insumo.Reconstituir(7, "Óleo", "Descrição", 22m, true, 40, 4));

        var resultado = await CriarAlterarQuantidade().ExecutarAsync(10, 1, 6, _ct);

        Assert.NotNull(resultado);
        Assert.Equal(6, resultado.Quantidade);
        Assert.Equal(22m, resultado.ValorCobrado);
        _insumoRepositoryMock.Verify(r => r.AdicionarReservaAsync(7, 2, _ct), Times.Once);
        _insumoRepositoryMock.Verify(r => r.RetirarReservaAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AlterarQuantidade_ReducaoDeQuantidade_DeveLiberarADiferenca()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterInsumosAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync([OrdemServicoInsumo.Reconstituir(1, 10, 7, 4, 20m)]);
        _insumoRepositoryMock.Setup(r => r.ObterPorIdAsync(7, _ct)).ReturnsAsync(Insumo.Reconstituir(7, "Óleo", "Descrição", 20m, true, 40, 4));

        var resultado = await CriarAlterarQuantidade().ExecutarAsync(10, 1, 1, _ct);

        Assert.NotNull(resultado);
        Assert.Equal(1, resultado.Quantidade);
        _insumoRepositoryMock.Verify(r => r.RetirarReservaAsync(7, 3, _ct), Times.Once);
        _insumoRepositoryMock.Verify(r => r.AdicionarReservaAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AlterarQuantidade_ItemInexistente_DeveRetornarNull()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _ordemServicoRepositoryMock.Setup(r => r.ObterInsumosAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync([]);

        Assert.Null(await CriarAlterarQuantidade().ExecutarAsync(10, 99, 4, _ct));
    }

    #endregion
}
