using Moq;
using Oficina.Application.Interfaces.Resources;
using Oficina.Application.UseCases.OrdensServico;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Tests.Application.UseCases.OrdensServico;

public class CadastrarOrdemServicoUseCaseTests
{
    private static readonly DateTimeOffset Agora = new(2026, 1, 15, 10, 0, 0, TimeSpan.Zero);

    private readonly Mock<IOrdemServicoRepository> _ordemServicoRepositoryMock = new();
    private readonly Mock<ICurrentUser> _currentUserMock = new();
    private readonly Mock<TimeProvider> _timeProviderMock = new();
    private readonly CadastrarOrdemServicoUseCase _sut;
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    public CadastrarOrdemServicoUseCaseTests()
    {
        _timeProviderMock.Setup(t => t.GetUtcNow()).Returns(Agora);
        _currentUserMock.Setup(c => c.IdColaborador).Returns(9);

        _sut = new CadastrarOrdemServicoUseCase(_ordemServicoRepositoryMock.Object, _currentUserMock.Object, _timeProviderMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_DeveCriarOsEmNomeDoColaboradorLogado()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.AdicionarAsync(It.IsAny<OrdemServico>(), 9, Agora.DateTime, _ct))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 0m, StatusOs.Recebida));

        var resultado = await _sut.ExecutarAsync(3, _ct);

        Assert.Equal(1, resultado.IdOs);
        Assert.Equal(3, resultado.IdVeiculo);
        Assert.Equal(StatusOs.Recebida, resultado.Status);
        _ordemServicoRepositoryMock.Verify(r => r.AdicionarAsync(It.Is<OrdemServico>(os => os.IdVeiculo == 3), 9, Agora.DateTime, _ct), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_SemColaboradorVinculado_DeveLancarInvalidOperationException()
    {
        _currentUserMock.Setup(c => c.IdColaborador).Returns((int?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecutarAsync(3, _ct));
        _ordemServicoRepositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<OrdemServico>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecutarAsync_VeiculoInvalido_DeveLancarArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.ExecutarAsync(0, _ct));
    }
}
