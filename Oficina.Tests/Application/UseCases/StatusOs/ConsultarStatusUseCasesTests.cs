using Moq;
using Oficina.Application.UseCases.StatusOS;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Application.Tests.UseCases.StatusOs.StatusTestData;

namespace Oficina.Application.Tests.UseCases.StatusOs;

/// <summary>
/// Casos de uso de consulta: obter por id e listar.
/// </summary>
public class ConsultarStatusUseCasesTests
{
    private readonly Mock<IStatusRepository> _repositoryMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    #region ObterStatusPorIdUseCase

    [Fact]
    public async Task ObterPorId_StatusExistente_DeveRetornarOutputMapeado()
    {
        var entidade = CriarEntidade();
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(entidade);

        var result = await new ObterStatusPorIdUseCase(_repositoryMock.Object).ExecutarAsync(1, _ct);

        Assert.NotNull(result);
        Assert.Equal(entidade.IdStatus, result!.IdStatus);
        Assert.Equal(entidade.Nome, result.Nome);
    }

    [Fact]
    public async Task ObterPorId_StatusInexistente_DeveRetornarNull()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Status?)null);

        var result = await new ObterStatusPorIdUseCase(_repositoryMock.Object).ExecutarAsync(99, _ct);

        Assert.Null(result);
    }

    #endregion

    #region ListarStatusUseCase

    [Fact]
    public async Task Listar_ComStatus_DeveRetornarTodosMapeados()
    {
        var entidades = new List<Status> { CriarEntidade(1, "Recebida"), CriarEntidade(2, "Em diagnóstico") };
        _repositoryMock.Setup(r => r.ObterTodosAsync(_ct)).ReturnsAsync(entidades);

        var result = await new ListarStatusUseCase(_repositoryMock.Object).ExecutarAsync(_ct);

        Assert.Equal(entidades.Select(e => e.IdStatus), result.Select(r => r.IdStatus));
        Assert.Equal(entidades.Select(e => e.Nome), result.Select(r => r.Nome));
    }

    [Fact]
    public async Task Listar_SemStatus_DeveRetornarListaVazia()
    {
        _repositoryMock.Setup(r => r.ObterTodosAsync(_ct)).ReturnsAsync(new List<Status>());

        var result = await new ListarStatusUseCase(_repositoryMock.Object).ExecutarAsync(_ct);

        Assert.Empty(result);
    }

    #endregion
}
