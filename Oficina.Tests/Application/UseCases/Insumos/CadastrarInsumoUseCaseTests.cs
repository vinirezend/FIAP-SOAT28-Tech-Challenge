using Moq;
using Oficina.Application.UseCases.Insumos;
using Oficina.Application.UseCases.Insumos.Dtos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Tests.Application.UseCases.Insumos.InsumoTestData;

namespace Oficina.Tests.Application.UseCases.Insumos;

public class CadastrarInsumoUseCaseTests
{
    private readonly Mock<IInsumoRepository> _repositoryMock = new();
    private readonly CadastrarInsumoUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public CadastrarInsumoUseCaseTests()
    {
        _sut = new CadastrarInsumoUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_DadosValidos_DevePersistirERetornarOutput()
    {
        var input = new CadastrarInsumoInput(Nome, Descricao, ValorUnitario, QuantidadeEstoque);
        _repositoryMock
            .Setup(r => r.AdicionarAsync(It.IsAny<Insumo>(), _ct))
            .ReturnsAsync((Insumo i, CancellationToken _) => i);

        var result = await _sut.ExecutarAsync(input, _ct);

        Assert.Equal(input.Nome, result.Nome);
        Assert.Equal(input.Descricao, result.Descricao);
        Assert.Equal(input.ValorUnitario, result.ValorUnitario);
        Assert.Equal(input.QuantidadeEstoque, result.QuantidadeEstoque);
        Assert.True(result.Ativo);
        Assert.Equal(0, result.QuantidadeReservada);

        _repositoryMock.Verify(r => r.AdicionarAsync(
            It.Is<Insumo>(i => i.Nome == input.Nome
                             && i.Descricao == input.Descricao
                             && i.ValorUnitario == input.ValorUnitario
                             && i.QuantidadeEstoque == input.QuantidadeEstoque),
            _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_ValorUnitarioInvalido_DeveLancarExcecaoENaoPersistir()
    {
        var input = new CadastrarInsumoInput(Nome, Descricao, ValorUnitarioInvalido, QuantidadeEstoque);

        await Assert.ThrowsAnyAsync<Exception>(() => _sut.ExecutarAsync(input, _ct));

        _repositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Insumo>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
