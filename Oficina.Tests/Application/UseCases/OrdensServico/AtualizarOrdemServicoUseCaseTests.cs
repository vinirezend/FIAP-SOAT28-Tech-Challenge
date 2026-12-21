using Moq;
using Oficina.Application.UseCases.OrdensServico;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Tests.Application.UseCases.OrdensServico;

public class AtualizarOrdemServicoUseCaseTests
{
    private readonly Mock<IOrdemServicoRepository> _ordemServicoRepositoryMock = new();
    private readonly AtualizarOrdemServicoUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public AtualizarOrdemServicoUseCaseTests()
    {
        _sut = new AtualizarOrdemServicoUseCase(_ordemServicoRepositoryMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_OsExistente_DeveAtualizarVeiculo()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, _ct))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 0m, StatusOs.Recebida));

        var resultado = await _sut.ExecutarAsync(1, 8, _ct);

        Assert.NotNull(resultado);
        Assert.Equal(8, resultado.IdVeiculo);
        _ordemServicoRepositoryMock.Verify(r => r.AtualizarAsync(It.Is<OrdemServico>(os => os.IdVeiculo == 8), _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_OsInexistente_DeveRetornarNull()
    {
        _ordemServicoRepositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((OrdemServico?)null);

        Assert.Null(await _sut.ExecutarAsync(99, 8, _ct));
    }

    [Fact]
    public async Task ExecutarAsync_OsEmExecucao_DeveLancarInvalidOperationException()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, _ct))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 0m, StatusOs.EmExecucao));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecutarAsync(1, 8, _ct));
    }
}
