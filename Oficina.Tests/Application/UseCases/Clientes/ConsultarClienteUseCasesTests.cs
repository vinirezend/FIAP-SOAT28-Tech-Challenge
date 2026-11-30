using Moq;
using Oficina.Application.UseCases.Clientes;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using static Oficina.Application.Tests.UseCases.Clientes.ClienteTestData;

namespace Oficina.Application.Tests.UseCases.Clientes;

/// <summary>
/// Casos de uso de consulta: obter por id, obter por documento e listar.
/// </summary>
public class ConsultarClienteUseCasesTests
{
    private readonly Mock<IClienteRepository> _repositoryMock = new();
    private readonly CancellationToken _ct = new CancellationTokenSource().Token;

    #region ObterClientePorIdUseCase

    [Fact]
    public async Task ObterPorId_ClienteExistente_DeveRetornarOutputMapeado()
    {
        var entidade = CriarEntidade();
        _repositoryMock.Setup(r => r.ObterPorIdAsync(1, _ct)).ReturnsAsync(entidade);

        var result = await new ObterClientePorIdUseCase(_repositoryMock.Object).ExecutarAsync(1, _ct);

        Assert.NotNull(result);
        Assert.Equal(entidade.IdCliente, result!.IdCliente);
        Assert.Equal(entidade.Nome, result.Nome);
        Assert.Equal(entidade.Documento.Numero, result.Documento);
        Assert.Equal(entidade.Documento.Tipo.ToString(), result.TipoDocumento);
        Assert.Equal(entidade.Email.Endereco, result.Email);
        Assert.Equal(entidade.Telefone.Numero, result.Telefone);
    }

    [Fact]
    public async Task ObterPorId_ClienteInexistente_DeveRetornarNull()
    {
        _repositoryMock.Setup(r => r.ObterPorIdAsync(99, _ct)).ReturnsAsync((Cliente?)null);

        var result = await new ObterClientePorIdUseCase(_repositoryMock.Object).ExecutarAsync(99, _ct);

        Assert.Null(result);
    }

    #endregion

    #region ObterClientePorDocumentoUseCase

    [Fact]
    public async Task ObterPorDocumento_ClienteExistente_DeveRetornarOutput()
    {
        var entidade = CriarEntidade();
        _repositoryMock.Setup(r => r.ObterPorDocumentoAsync(Documento, _ct)).ReturnsAsync(entidade);

        var result = await new ObterClientePorDocumentoUseCase(_repositoryMock.Object).ExecutarAsync(Documento, _ct);

        Assert.NotNull(result);
        Assert.Equal(entidade.Nome, result!.Nome);
        Assert.Equal(entidade.Documento.Numero, result.Documento);
    }

    [Fact]
    public async Task ObterPorDocumento_ClienteInexistente_DeveRetornarNull()
    {
        _repositoryMock.Setup(r => r.ObterPorDocumentoAsync("00000000000", _ct)).ReturnsAsync((Cliente?)null);

        var result = await new ObterClientePorDocumentoUseCase(_repositoryMock.Object).ExecutarAsync("00000000000", _ct);

        Assert.Null(result);
    }

    #endregion

    #region ListarClientesUseCase

    [Fact]
    public async Task Listar_ComClientes_DeveRetornarTodosMapeados()
    {
        var entidades = new List<Cliente> { CriarEntidade("Cliente 1"), CriarEntidade("Cliente 2") };
        _repositoryMock.Setup(r => r.ObterTodosAsync(_ct)).ReturnsAsync(entidades);

        var result = await new ListarClientesUseCase(_repositoryMock.Object).ExecutarAsync(_ct);

        Assert.Equal(entidades.Select(e => e.Nome), result.Select(r => r.Nome));
    }

    [Fact]
    public async Task Listar_SemClientes_DeveRetornarListaVazia()
    {
        _repositoryMock.Setup(r => r.ObterTodosAsync(_ct)).ReturnsAsync(new List<Cliente>());

        var result = await new ListarClientesUseCase(_repositoryMock.Object).ExecutarAsync(_ct);

        Assert.Empty(result);
    }

    #endregion
}
