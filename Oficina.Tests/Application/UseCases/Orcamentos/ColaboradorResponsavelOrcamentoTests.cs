using Moq;
using Oficina.Application.UseCases.Orcamentos;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Tests.Application.UseCases.Orcamentos;

public class ColaboradorResponsavelOrcamentoTests
{
    private readonly Mock<IOrdemServicoRepository> _ordemServicoRepositoryMock = new();
    private readonly ColaboradorResponsavelOrcamento _sut;

    public ColaboradorResponsavelOrcamentoTests()
    {
        _sut = new ColaboradorResponsavelOrcamento(_ordemServicoRepositoryMock.Object);
    }

    [Fact]
    public async Task ObterAsync_ComHistoricoDeAprovacao_DeveRetornarOColaboradorQuePosEmAprovacao()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterHistoricoStatusAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                OrdemServicoStatus.Reconstituir(1, 1, StatusOs.Recebida, 2, DateTime.UtcNow),
                OrdemServicoStatus.Reconstituir(2, 1, StatusOs.AguardandoAprovacao, 4, DateTime.UtcNow)
            ]);

        Assert.Equal(4, await _sut.ObterAsync(1));
    }

    [Fact]
    public async Task ObterAsync_HistoricoComMaisDeUmaAguardandoAprovacao_DeveRetornarAUltima()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterHistoricoStatusAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                OrdemServicoStatus.Reconstituir(1, 1, StatusOs.AguardandoAprovacao, 4, DateTime.UtcNow),
                OrdemServicoStatus.Reconstituir(2, 1, StatusOs.EmExecucao, 5, DateTime.UtcNow),
                OrdemServicoStatus.Reconstituir(3, 1, StatusOs.AguardandoAprovacao, 6, DateTime.UtcNow)
            ]);

        Assert.Equal(6, await _sut.ObterAsync(1));
    }

    [Fact]
    public async Task ObterAsync_SemRegistroDeAguardandoAprovacao_DeveLancarInvalidOperationException()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterHistoricoStatusAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync([OrdemServicoStatus.Reconstituir(1, 1, StatusOs.Recebida, 2, DateTime.UtcNow)]);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ObterAsync(1));
    }
}
