using Moq;
using Oficina.Application.UseCases.Servicos;
using Oficina.Application.UseCases.Servicos.Dtos;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Tests.Application.UseCases.Servicos.ServicoTestData;

namespace Oficina.Tests.Application.UseCases.Servicos;

public class CadastrarServicoUseCaseTests
{
    private readonly Mock<IServicoRepository> _repositoryMock = new();
    private readonly CadastrarServicoUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public CadastrarServicoUseCaseTests()
    {
        _sut = new CadastrarServicoUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_DadosValidos_DevePersistirERetornarOutput()
    {
        var input = new CadastrarServicoInput(Nome, Descricao, ValorEstipulado);
        _repositoryMock
            .Setup(r => r.AdicionarAsync(It.IsAny<Servico>(), _ct))
            .ReturnsAsync((Servico s, CancellationToken _) => s);

        var result = await _sut.ExecutarAsync(input, _ct);

        Assert.Equal(input.Nome, result.Nome);
        Assert.Equal(input.Descricao, result.Descricao);
        Assert.Equal(input.ValorEstipulado, result.ValorEstipulado);
        Assert.True(result.Ativo);

        _repositoryMock.Verify(r => r.AdicionarAsync(
            It.Is<Servico>(s => s.Nome == input.Nome
                              && s.Descricao == input.Descricao
                              && s.ValorEstipulado == input.ValorEstipulado),
            _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_ValorEstipuladoInvalido_DeveLancarExcecaoENaoPersistir()
    {
        var input = new CadastrarServicoInput(Nome, Descricao, ValorEstipuladoInvalido);

        await Assert.ThrowsAnyAsync<Exception>(() => _sut.ExecutarAsync(input, _ct));

        _repositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Servico>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
