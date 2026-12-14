using Moq;
using Oficina.Application.UseCases.Insumos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Tests.Application.UseCases.Insumos.InsumoTestData;

namespace Oficina.Tests.Application.UseCases.Insumos;

/// <summary>
/// Casos de uso de leitura: obter por id, listar e pesquisar.
/// </summary>
public class ConsultarInsumoUseCasesTests
{
    private readonly Mock<IInsumoRepository> _repositoryMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    #region ObterInsumoPorIdUseCase

    [Fact]
    public async Task ObterPorId_InsumoExistente_DeveRetornarOutputMapeado()
    {
        var entidade = CriarEntidade();
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(entidade);
        var sut = new ObterInsumoPorIdUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(1, _ct);

        Assert.NotNull(result);
        Assert.Equal(entidade.Nome, result!.Nome);
        Assert.Equal(entidade.ValorUnitario, result.ValorUnitario);
    }

    [Fact]
    public async Task ObterPorId_InsumoInexistente_DeveRetornarNull()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Insumo?)null);
        var sut = new ObterInsumoPorIdUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(99, _ct);

        Assert.Null(result);
    }

    #endregion

    #region ListarInsumosUseCase

    [Fact]
    public async Task Listar_ComInsumos_DeveRetornarTodosMapeados()
    {
        var entidades = new List<Insumo> { CriarEntidade("Óleo"), CriarEntidade("Filtro") };
        _repositoryMock.Setup(r => r.ObterTodosAsync(_ct)).ReturnsAsync(entidades);
        var sut = new ListarInsumosUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(_ct);

        Assert.Equal(2, result.Count);
        Assert.Equal(entidades.Select(e => e.Nome), result.Select(r => r.Nome));
    }

    [Fact]
    public async Task Listar_SemInsumos_DeveRetornarListaVazia()
    {
        _repositoryMock.Setup(r => r.ObterTodosAsync(_ct)).ReturnsAsync(new List<Insumo>());
        var sut = new ListarInsumosUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(_ct);

        Assert.Empty(result);
    }

    #endregion

    #region PesquisarInsumosUseCase

    [Fact]
    public async Task Pesquisar_ComResultado_DeveRetornarMapeados()
    {
        var entidades = new List<Insumo> { CriarEntidade("Óleo A") };
        _repositoryMock.Setup(r => r.PesquisarAsync("óleo", _ct)).ReturnsAsync(entidades);
        var sut = new PesquisarInsumosUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync("óleo", _ct);

        Assert.Single(result);
        Assert.Equal("Óleo A", result[0].Nome);
    }

    [Fact]
    public async Task Pesquisar_SemResultado_DeveRetornarListaVazia()
    {
        _repositoryMock.Setup(r => r.PesquisarAsync("zzz", _ct)).ReturnsAsync((IReadOnlyList<Insumo>?)null);
        var sut = new PesquisarInsumosUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync("zzz", _ct);

        Assert.Empty(result);
    }

    #endregion
}
