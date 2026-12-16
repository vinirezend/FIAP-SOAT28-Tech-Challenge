using Moq;
using Oficina.Application.UseCases.Servicos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Tests.Application.UseCases.Servicos.ServicoTestData;

namespace Oficina.Tests.Application.UseCases.Servicos;

/// <summary>
/// Casos de uso de leitura: obter por id, listar e pesquisar.
/// </summary>
public class ConsultarServicoUseCasesTests
{
    private readonly Mock<IServicoRepository> _repositoryMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    #region ObterServicoPorIdUseCase

    [Fact]
    public async Task ObterPorId_ServicoExistente_DeveRetornarOutputMapeado()
    {
        var entidade = CriarEntidade();
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(entidade);
        var sut = new ObterServicoPorIdUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(1, _ct);

        Assert.NotNull(result);
        Assert.Equal(entidade.Nome, result!.Nome);
        Assert.Equal(entidade.ValorEstipulado, result.ValorEstipulado);
    }

    [Fact]
    public async Task ObterPorId_ServicoInexistente_DeveRetornarNull()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Servico?)null);
        var sut = new ObterServicoPorIdUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(99, _ct);

        Assert.Null(result);
    }

    #endregion

    #region ListarServicosUseCase

    [Fact]
    public async Task Listar_ComServicos_DeveRetornarTodosMapeados()
    {
        var entidades = new List<Servico> { CriarEntidade("Troca de óleo"), CriarEntidade("Alinhamento") };
        _repositoryMock.Setup(r => r.ObterTodosAsync(_ct)).ReturnsAsync(entidades);
        var sut = new ListarServicosUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(_ct);

        Assert.Equal(2, result.Count);
        Assert.Equal(entidades.Select(e => e.Nome), result.Select(r => r.Nome));
    }

    [Fact]
    public async Task Listar_SemServicos_DeveRetornarListaVazia()
    {
        _repositoryMock.Setup(r => r.ObterTodosAsync(_ct)).ReturnsAsync(new List<Servico>());
        var sut = new ListarServicosUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(_ct);

        Assert.Empty(result);
    }

    #endregion

    #region PesquisarServicoUseCase

    [Fact]
    public async Task Pesquisar_ComResultado_DeveRetornarMapeados()
    {
        var entidades = new List<Servico> { CriarEntidade("Troca de óleo") };
        _repositoryMock.Setup(r => r.PesquisarAsync("óleo", _ct)).ReturnsAsync(entidades);
        var sut = new PesquisarServicoUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync("óleo", _ct);

        Assert.Single(result);
        Assert.Equal("Troca de óleo", result[0].Nome);
    }

    [Fact]
    public async Task Pesquisar_SemResultado_DeveRetornarListaVazia()
    {
        _repositoryMock.Setup(r => r.PesquisarAsync("zzz", _ct)).ReturnsAsync((IReadOnlyList<Servico>?)null);
        var sut = new PesquisarServicoUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync("zzz", _ct);

        Assert.Empty(result);
    }

    #endregion
}
