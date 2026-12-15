using Moq;
using Oficina.Application.UseCases.Colaboradores;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Application.Tests.UseCases.Colaboradores.ColaboradorTestData;

namespace Oficina.Application.Tests.UseCases.Colaboradores;

/// <summary>
/// Casos de uso de consulta: obter por id e listar.
/// </summary>
public class ConsultarColaboradorUseCasesTests
{
    private readonly Mock<IColaboradorRepository> _repositoryMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    #region ObterColaboradorPorIdUseCase

    [Fact]
    public async Task ObterPorId_ColaboradorExistente_DeveRetornarOutputMapeado()
    {
        var entidade = CriarEntidade();
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(entidade);

        var result = await new ObterColaboradorPorIdUseCase(_repositoryMock.Object).ExecutarAsync(1, _ct);

        Assert.NotNull(result);
        Assert.Equal(entidade.IdColaborador, result!.IdColaborador);
        Assert.Equal(entidade.Nome, result.Nome);
        Assert.Equal(entidade.Cpf.Numero, result.Cpf);
        Assert.Equal(entidade.Email.Endereco, result.Email);
        Assert.Equal(entidade.Ativo, result.Ativo);
        Assert.Equal((int)entidade.IdDepartamento, result.IdDepartamento);
        Assert.Equal(entidade.IdUsuario, result.IdUsuario);
    }

    [Fact]
    public async Task ObterPorId_ColaboradorInexistente_DeveRetornarNull()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Colaborador?)null);

        var result = await new ObterColaboradorPorIdUseCase(_repositoryMock.Object).ExecutarAsync(99, _ct);

        Assert.Null(result);
    }

    #endregion

    #region ListarColaboradoresUseCase

    [Fact]
    public async Task Listar_ComColaboradores_DeveRetornarTodosMapeados()
    {
        var entidades = new List<Colaborador> { CriarEntidade("Colaborador 1"), CriarEntidade("Colaborador 2") };
        _repositoryMock.Setup(r => r.ObterTodosAsync(_ct)).ReturnsAsync(entidades);

        var result = await new ListarColaboradoresUseCase(_repositoryMock.Object).ExecutarAsync(_ct);

        Assert.Equal(entidades.Select(e => e.Nome), result.Select(r => r.Nome));
    }

    [Fact]
    public async Task Listar_SemColaboradores_DeveRetornarListaVazia()
    {
        _repositoryMock.Setup(r => r.ObterTodosAsync(_ct)).ReturnsAsync(new List<Colaborador>());

        var result = await new ListarColaboradoresUseCase(_repositoryMock.Object).ExecutarAsync(_ct);

        Assert.Empty(result);
    }

    #endregion
}
