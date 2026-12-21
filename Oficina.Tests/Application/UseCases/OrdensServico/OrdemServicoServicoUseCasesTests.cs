using Moq;
using Oficina.Application.UseCases.OrdensServico;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Tests.Application.UseCases.OrdensServico;

/// <summary>
/// Sub-recurso Serviços da OS: listar, adicionar, remover e alterar quantidade.
/// </summary>
public class OrdemServicoServicoUseCasesTests
{
    private readonly Mock<IOrdemServicoRepository> _ordemServicoRepositoryMock = new();
    private readonly Mock<IServicoRepository> _servicoRepositoryMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    private void ConfigurarOs(int idOs, StatusOs? status) =>
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(idOs, It.IsAny<CancellationToken>()))
            .ReturnsAsync(OrdemServico.Reconstituir(idOs, 3, null, null, 0m, status));

    #region ListarServicosDaOrdemServicoUseCase

    [Fact]
    public async Task Listar_OsExistente_DeveRetornarItensMapeados()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterServicosAsync(10, _ct))
            .ReturnsAsync([OrdemServicoServico.Reconstituir(1, 10, 5, 2, 80m)]);

        var resultado = await new ListarServicosDaOrdemServicoUseCase(_ordemServicoRepositoryMock.Object).ExecutarAsync(10, _ct);

        Assert.NotNull(resultado);
        var item = Assert.Single(resultado);
        Assert.Equal(160m, item.ValorTotal);
    }

    [Fact]
    public async Task Listar_OsInexistente_DeveRetornarNull()
    {
        _ordemServicoRepositoryMock.Setup(r => r.ObterPorIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((OrdemServico?)null);

        Assert.Null(await new ListarServicosDaOrdemServicoUseCase(_ordemServicoRepositoryMock.Object).ExecutarAsync(99, _ct));
    }

    #endregion

    #region AdicionarServicoNaOrdemServicoUseCase

    private AdicionarServicoNaOrdemServicoUseCase CriarAdicionar() => new(_ordemServicoRepositoryMock.Object, _servicoRepositoryMock.Object);

    [Fact]
    public async Task Adicionar_ServicoAtivo_DeveIncluirComValorEstipulado()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _servicoRepositoryMock.Setup(r => r.ObterPorIdAsync(5, _ct)).ReturnsAsync(Servico.Reconstituir(5, "Troca de óleo", "Descrição", 80m, true));
        _ordemServicoRepositoryMock
            .Setup(r => r.AdicionarServicoAsync(It.IsAny<OrdemServicoServico>(), _ct))
            .ReturnsAsync((OrdemServicoServico item, CancellationToken _) => item);

        var resultado = await CriarAdicionar().ExecutarAsync(10, 5, 2, _ct);

        Assert.NotNull(resultado);
        Assert.Equal(80m, resultado.ValorCobrado);
        Assert.Equal(2, resultado.Quantidade);
    }

    [Fact]
    public async Task Adicionar_OsInexistente_DeveRetornarNull()
    {
        _ordemServicoRepositoryMock.Setup(r => r.ObterPorIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((OrdemServico?)null);

        Assert.Null(await CriarAdicionar().ExecutarAsync(99, 5, 2, _ct));
    }

    [Fact]
    public async Task Adicionar_OsEmExecucao_DeveLancarInvalidOperationException()
    {
        ConfigurarOs(10, StatusOs.EmExecucao);

        await Assert.ThrowsAsync<InvalidOperationException>(() => CriarAdicionar().ExecutarAsync(10, 5, 2, _ct));
    }

    [Fact]
    public async Task Adicionar_ServicoInativo_DeveLancarInvalidOperationException()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _servicoRepositoryMock.Setup(r => r.ObterPorIdAsync(5, _ct)).ReturnsAsync(Servico.Reconstituir(5, "X", "Y", 80m, false));

        await Assert.ThrowsAsync<InvalidOperationException>(() => CriarAdicionar().ExecutarAsync(10, 5, 2, _ct));
    }

    #endregion

    #region RemoverServicoDaOrdemServicoUseCase

    [Fact]
    public async Task Remover_ItemExistente_DeveRemoverERetornarTrue()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterServicosAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync([OrdemServicoServico.Reconstituir(1, 10, 5, 2, 80m)]);

        var resultado = await new RemoverServicoDaOrdemServicoUseCase(_ordemServicoRepositoryMock.Object).ExecutarAsync(10, 1, _ct);

        Assert.True(resultado);
        _ordemServicoRepositoryMock.Verify(r => r.RemoverServicoAsync(It.Is<OrdemServicoServico>(i => i.IdOsServico == 1), _ct), Times.Once);
    }

    [Fact]
    public async Task Remover_ItemInexistente_DeveRetornarFalse()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _ordemServicoRepositoryMock.Setup(r => r.ObterServicosAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync([]);

        Assert.False(await new RemoverServicoDaOrdemServicoUseCase(_ordemServicoRepositoryMock.Object).ExecutarAsync(10, 99, _ct));
    }

    [Fact]
    public async Task Remover_OsInexistente_DeveRetornarFalse()
    {
        _ordemServicoRepositoryMock.Setup(r => r.ObterPorIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((OrdemServico?)null);

        Assert.False(await new RemoverServicoDaOrdemServicoUseCase(_ordemServicoRepositoryMock.Object).ExecutarAsync(99, 1, _ct));
    }

    #endregion

    #region AlterarQuantidadeServicoDaOrdemServicoUseCase

    private AlterarQuantidadeServicoDaOrdemServicoUseCase CriarAlterarQuantidade() => new(_ordemServicoRepositoryMock.Object, _servicoRepositoryMock.Object);

    [Fact]
    public async Task AlterarQuantidade_ItemExistente_DeveAtualizarQuantidadeEValor()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterServicosAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync([OrdemServicoServico.Reconstituir(1, 10, 5, 2, 80m)]);
        _servicoRepositoryMock.Setup(r => r.ObterPorIdAsync(5, _ct)).ReturnsAsync(Servico.Reconstituir(5, "Troca de óleo", "Descrição", 95m, true));

        var resultado = await CriarAlterarQuantidade().ExecutarAsync(10, 1, 4, _ct);

        Assert.NotNull(resultado);
        Assert.Equal(4, resultado.Quantidade);
        Assert.Equal(95m, resultado.ValorCobrado);
    }

    [Fact]
    public async Task AlterarQuantidade_ItemInexistente_DeveRetornarNull()
    {
        ConfigurarOs(10, StatusOs.Recebida);
        _ordemServicoRepositoryMock.Setup(r => r.ObterServicosAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync([]);

        Assert.Null(await CriarAlterarQuantidade().ExecutarAsync(10, 99, 4, _ct));
    }

    #endregion
}
