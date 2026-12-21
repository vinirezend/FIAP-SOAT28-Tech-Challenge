using Moq;
using Oficina.Application.UseCases.OrdensServico;
using Oficina.Domain.Entities;
using Oficina.Domain.Enum;
using Oficina.Domain.Interfaces.Repositories;
using Oficina.Domain.Models;

namespace Oficina.Tests.Application.UseCases.OrdensServico;

/// <summary>
/// Casos de uso de consulta: obter por id, listar, listar por veículo, histórico de status e tempo médio.
/// </summary>
public class OrdemServicoConsultaUseCasesTests
{
    private readonly Mock<IOrdemServicoRepository> _ordemServicoRepositoryMock = new();
    private readonly Mock<IServicoRepository> _servicoRepositoryMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    #region ObterOrdemServicoPorIdUseCase

    [Fact]
    public async Task ObterPorId_OsExistente_DeveRetornarMapeada()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, _ct))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 150m, StatusOs.Recebida));

        var resultado = await new ObterOrdemServicoPorIdUseCase(_ordemServicoRepositoryMock.Object).ExecutarAsync(1, _ct);

        Assert.NotNull(resultado);
        Assert.Equal(1, resultado.IdOs);
        Assert.Equal(3, resultado.IdVeiculo);
        Assert.Equal(StatusOs.Recebida, resultado.Status);
    }

    [Fact]
    public async Task ObterPorId_OsInexistente_DeveRetornarNull()
    {
        _ordemServicoRepositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((OrdemServico?)null);

        Assert.Null(await new ObterOrdemServicoPorIdUseCase(_ordemServicoRepositoryMock.Object).ExecutarAsync(99, _ct));
    }

    #endregion

    #region ListarOrdemServicoUseCase

    [Fact]
    public async Task Listar_DeveRetornarTodasMapeadas()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterTodosAsync(_ct))
            .ReturnsAsync([
                OrdemServico.Reconstituir(1, 3, null, null, 150m, StatusOs.Recebida),
                OrdemServico.Reconstituir(2, 4, null, null, 200m, StatusOs.EmExecucao)
            ]);

        var resultado = await new ListarOrdemServicoUseCase(_ordemServicoRepositoryMock.Object).ExecutarAsync(_ct);

        Assert.Equal(2, resultado.Count);
        Assert.Equal(1, resultado[0].IdOs);
        Assert.Equal(2, resultado[1].IdOs);
    }

    #endregion

    #region ListarOrdemServicoPorVeiculoUseCase

    [Fact]
    public async Task ListarPorVeiculo_DeveRetornarAsDoVeiculo()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorVeiculoAsync(3, _ct))
            .ReturnsAsync([OrdemServico.Reconstituir(1, 3, null, null, 150m, StatusOs.Recebida)]);

        var resultado = await new ListarOrdemServicoPorVeiculoUseCase(_ordemServicoRepositoryMock.Object).ExecutarAsync(3, _ct);

        Assert.Single(resultado);
        Assert.Equal(3, resultado[0].IdVeiculo);
    }

    #endregion

    #region ObterHistoricoStatusOrdemServicoUseCase

    [Fact]
    public async Task ObterHistoricoStatus_OsExistente_DeveRetornarHistoricoMapeado()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterPorIdAsync(1, _ct))
            .ReturnsAsync(OrdemServico.Reconstituir(1, 3, null, null, 150m, StatusOs.Recebida));
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterHistoricoStatusAsync(1, _ct))
            .ReturnsAsync([OrdemServicoStatus.Reconstituir(10, 1, StatusOs.Recebida, 9, new DateTime(2026, 1, 1))]);

        var resultado = await new ObterHistoricoStatusOrdemServicoUseCase(_ordemServicoRepositoryMock.Object).ExecutarAsync(1, _ct);

        Assert.NotNull(resultado);
        var item = Assert.Single(resultado);
        Assert.Equal(StatusOs.Recebida, item.Status);
        Assert.Equal(9, item.IdColaborador);
    }

    [Fact]
    public async Task ObterHistoricoStatus_OsInexistente_DeveRetornarNull()
    {
        _ordemServicoRepositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((OrdemServico?)null);

        Assert.Null(await new ObterHistoricoStatusOrdemServicoUseCase(_ordemServicoRepositoryMock.Object).ExecutarAsync(99, _ct));
    }

    #endregion

    #region ObterTempoMedioExecucaoUseCase

    private ObterTempoMedioExecucaoUseCase CriarUseCase() => new(_ordemServicoRepositoryMock.Object, _servicoRepositoryMock.Object);

    [Fact]
    public async Task ObterTempoMedio_SemFiltros_DeveRetornarMapeado()
    {
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterTempoMedioExecucaoAsync(null, null, null, _ct))
            .ReturnsAsync(new TempoMedioExecucao(3, TimeSpan.FromHours(2)));

        var resultado = await CriarUseCase().ExecutarAsync(null, null, null, _ct);

        Assert.NotNull(resultado);
        Assert.Equal(3, resultado.QuantidadeOrdens);
        Assert.Equal(TimeSpan.FromHours(2), resultado.TempoMedio);
    }

    [Fact]
    public async Task ObterTempoMedio_DataInicialMaiorQueFinal_DeveLancarArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            CriarUseCase().ExecutarAsync(new DateOnly(2026, 2, 1), new DateOnly(2026, 1, 1), null, _ct));
    }

    [Fact]
    public async Task ObterTempoMedio_ServicoInexistente_DeveRetornarNull()
    {
        _servicoRepositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Servico?)null);

        Assert.Null(await CriarUseCase().ExecutarAsync(null, null, 99, _ct));
    }

    [Fact]
    public async Task ObterTempoMedio_ComPeriodo_DeveConverterParaUtcNoHorarioDeBrasilia()
    {
        DateTime? capturadoInicio = null;
        DateTime? capturadoFim = null;
        _ordemServicoRepositoryMock
            .Setup(r => r.ObterTempoMedioExecucaoAsync(It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), null, _ct))
            .Callback<DateTime?, DateTime?, int?, CancellationToken>((inicio, fim, _, _) => { capturadoInicio = inicio; capturadoFim = fim; })
            .ReturnsAsync(new TempoMedioExecucao(0, null));

        await CriarUseCase().ExecutarAsync(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), null, _ct);

        Assert.NotNull(capturadoInicio);
        Assert.NotNull(capturadoFim);
        Assert.True(capturadoFim > capturadoInicio);
    }

    #endregion
}
