using Moq;
using Oficina.Application.UseCases.Veiculos;
using Oficina.Application.UseCases.Veiculos.Dtos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Application.Tests.UseCases.Veiculos.VeiculoTestData;

namespace Oficina.Application.Tests.UseCases.Veiculos;

public class AtualizarVeiculoUseCaseTests
{
    private readonly Mock<IVeiculoRepository> _repositoryMock = new();
    private readonly AtualizarVeiculoUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public AtualizarVeiculoUseCaseTests()
    {
        _sut = new AtualizarVeiculoUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_VeiculoExistente_DeveAtualizarPersistirERetornarOutput()
    {
        var entidade = CriarEntidade("Modelo Antigo");
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(entidade);
        var input = new AtualizarVeiculoInput(1, 2, OutraPlaca, "Modelo Novo", "Marca Nova", 2022, IdTipoVeiculo);

        var result = await _sut.ExecutarAsync(input, _ct);

        Assert.NotNull(result);
        Assert.Equal(2, result!.IdCliente);
        Assert.Equal(OutraPlaca, result.Placa);
        Assert.Equal("Modelo Novo", result.Modelo);
        Assert.Equal("Marca Nova", result.Marca);
        Assert.Equal(2022, result.Ano);
        Assert.Equal(IdTipoVeiculo, result.IdTipoVeiculo);
        _repositoryMock.Verify(r => r.AtualizarAsync(entidade, _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_VeiculoInexistente_DeveRetornarNullENaoAtualizar()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Veiculo?)null);
        var input = new AtualizarVeiculoInput(99, IdCliente, Placa, Modelo, Marca, Ano, IdTipoVeiculo);

        var result = await _sut.ExecutarAsync(input, _ct);

        Assert.Null(result);
        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Veiculo>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecutarAsync_PlacaInvalida_DeveLancarExcecaoENaoAtualizar()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(CriarEntidade());
        var input = new AtualizarVeiculoInput(1, IdCliente, PlacaInvalida, Modelo, Marca, Ano, IdTipoVeiculo);

        await Assert.ThrowsAnyAsync<Exception>(() => _sut.ExecutarAsync(input, _ct));

        _repositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Veiculo>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
