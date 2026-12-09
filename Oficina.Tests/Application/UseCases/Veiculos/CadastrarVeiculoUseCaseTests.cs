using Moq;
using Oficina.Application.UseCases.Veiculos;
using Oficina.Application.UseCases.Veiculos.Dtos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Application.Tests.UseCases.Veiculos.VeiculoTestData;

namespace Oficina.Application.Tests.UseCases.Veiculos;

public class CadastrarVeiculoUseCaseTests
{
    private readonly Mock<IVeiculoRepository> _repositoryMock = new();
    private readonly CadastrarVeiculoUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public CadastrarVeiculoUseCaseTests()
    {
        _sut = new CadastrarVeiculoUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_DadosValidos_DevePersistirERetornarOutput()
    {
        var input = new CadastrarVeiculoInput(IdCliente, Placa, Modelo, Marca, Ano, IdTipoVeiculo);
        _repositoryMock
            .Setup(r => r.AdicionarAsync(It.IsAny<Veiculo>(), _ct))
            .ReturnsAsync((Veiculo v, CancellationToken _) => v);

        var result = await _sut.ExecutarAsync(input, _ct);

        Assert.Equal(input.IdCliente, result.IdCliente);
        Assert.Equal(input.Placa, result.Placa);
        Assert.Equal(input.Modelo, result.Modelo);
        Assert.Equal(input.Marca, result.Marca);
        Assert.Equal(input.Ano, result.Ano);
        Assert.Equal(input.IdTipoVeiculo, result.IdTipoVeiculo);

        _repositoryMock.Verify(r => r.AdicionarAsync(
            It.Is<Veiculo>(v => v.IdCliente == input.IdCliente
                             && v.Placa.Numero == input.Placa
                             && v.Modelo == input.Modelo
                             && v.Marca == input.Marca
                             && v.Ano == input.Ano
                             && (int)v.IdTipoVeiculo == input.IdTipoVeiculo),
            _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_PlacaInvalida_DeveLancarExcecaoENaoPersistir()
    {
        var input = new CadastrarVeiculoInput(IdCliente, PlacaInvalida, Modelo, Marca, Ano, IdTipoVeiculo);

        await Assert.ThrowsAnyAsync<Exception>(() => _sut.ExecutarAsync(input, _ct));

        _repositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Veiculo>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
