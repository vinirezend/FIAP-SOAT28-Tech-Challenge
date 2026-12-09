using Moq;
using Oficina.Application.UseCases.Veiculos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Application.Tests.UseCases.Veiculos.VeiculoTestData;

namespace Oficina.Application.Tests.UseCases.Veiculos;

/// <summary>
/// Casos de uso de leitura: obter por id, obter por placa e listar.
/// </summary>
public class ConsultarVeiculoUseCasesTests
{
    private readonly Mock<IVeiculoRepository> _repositoryMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    #region ObterVeiculoPorIdUseCase

    [Fact]
    public async Task ObterPorId_VeiculoExistente_DeveRetornarOutputMapeado()
    {
        var entidade = CriarEntidade();
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(entidade);
        var sut = new ObterVeiculoPorIdUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(1, _ct);

        Assert.NotNull(result);
        Assert.Equal(entidade.IdVeiculo, result!.IdVeiculo);
        Assert.Equal(entidade.IdCliente, result.IdCliente);
        Assert.Equal(entidade.Placa.Numero, result.Placa);
        Assert.Equal(entidade.Modelo, result.Modelo);
        Assert.Equal(entidade.Marca, result.Marca);
        Assert.Equal(entidade.Ano, result.Ano);
        Assert.Equal((int)entidade.IdTipoVeiculo, result.IdTipoVeiculo);
    }

    [Fact]
    public async Task ObterPorId_VeiculoInexistente_DeveRetornarNull()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Veiculo?)null);
        var sut = new ObterVeiculoPorIdUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(99, _ct);

        Assert.Null(result);
    }

    #endregion

    #region ObterVeiculoPorPlacaUseCase

    [Fact]
    public async Task ObterPorPlaca_VeiculoExistente_DeveRetornarOutput()
    {
        var entidade = CriarEntidade();
        _repositoryMock.Setup(r => r.ObterPorPlacaAsync(Placa, _ct)).ReturnsAsync(entidade);
        var sut = new ObterVeiculoPorPlacaUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(Placa, _ct);

        Assert.NotNull(result);
        Assert.Equal(entidade.Placa.Numero, result!.Placa);
        Assert.Equal(entidade.Modelo, result.Modelo);
    }

    [Fact]
    public async Task ObterPorPlaca_VeiculoInexistente_DeveRetornarNull()
    {
        _repositoryMock.Setup(r => r.ObterPorPlacaAsync("ZZZ0Z00", _ct)).ReturnsAsync((Veiculo?)null);
        var sut = new ObterVeiculoPorPlacaUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync("ZZZ0Z00", _ct);

        Assert.Null(result);
    }

    #endregion

    #region ListarVeiculosUseCase

    [Fact]
    public async Task Listar_ComVeiculos_DeveRetornarTodosMapeados()
    {
        var entidades = new List<Veiculo> { CriarEntidade("Gol"), CriarEntidade("Uno") };
        _repositoryMock.Setup(r => r.ObterTodosAsync(_ct)).ReturnsAsync(entidades);
        var sut = new ListarVeiculosUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(_ct);

        Assert.Equal(2, result.Count);
        Assert.Equal(entidades.Select(e => e.Modelo), result.Select(r => r.Modelo));
    }

    [Fact]
    public async Task Listar_SemVeiculos_DeveRetornarListaVazia()
    {
        _repositoryMock.Setup(r => r.ObterTodosAsync(_ct)).ReturnsAsync(new List<Veiculo>());
        var sut = new ListarVeiculosUseCase(_repositoryMock.Object);

        var result = await sut.ExecutarAsync(_ct);

        Assert.Empty(result);
    }

    #endregion
}
