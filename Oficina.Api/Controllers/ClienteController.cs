using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Oficina.Api.DTO.Cliente;
using Oficina.Api.Presenters;
using Oficina.Application.UseCases.Clientes.Dtos;
using Oficina.Application.UseCases.Clientes.Interfaces;

namespace Oficina.Api.Controllers;

/// <summary>
/// Cadastro de clientes da oficina (pessoa física ou jurídica).
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ClienteController(
    ICadastrarClienteUseCase cadastrarCliente,
    IAtualizarClienteUseCase atualizarCliente,
    IObterClientePorIdUseCase obterClientePorId,
    IObterClientePorDocumentoUseCase obterClientePorDocumento,
    IListarClientesUseCase listarClientes,
    IRemoverClienteUseCase removerCliente) : ControllerBase
{
    private const string clienteNaoEncontrado = "Cliente não encontrado.";

    /// <summary>
    /// Obtém um cliente pelo id.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<Results<Ok<ClienteResponse>, NotFound<string>>> ObterPorIdAsync(int id, CancellationToken cancellationToken) =>
        await obterClientePorId.ExecutarAsync(id, cancellationToken) is { } cliente
            ? TypedResults.Ok(ClientePresenter.ParaResponse(cliente))
            : TypedResults.NotFound(clienteNaoEncontrado);

    /// <summary>
    /// Obtém um cliente pelo documento (CPF ou CNPJ).
    /// </summary>
    [HttpGet("documento/{documento}")]
    public async Task<Results<Ok<ClienteResponse>, NotFound<string>>> ObterPorDocumentoAsync(string documento, CancellationToken cancellationToken) =>
        await obterClientePorDocumento.ExecutarAsync(documento, cancellationToken) is { } cliente
            ? TypedResults.Ok(ClientePresenter.ParaResponse(cliente))
            : TypedResults.NotFound(clienteNaoEncontrado);

    /// <summary>
    /// Lista todos os clientes.
    /// </summary>
    [HttpGet]
    public async Task<Ok<IEnumerable<ClienteResponse>>> ObterTodosAsync(CancellationToken cancellationToken) =>
        TypedResults.Ok((await listarClientes.ExecutarAsync(cancellationToken)).Select(ClientePresenter.ParaResponse));

    /// <summary>
    /// Cadastra um novo cliente; o tipo de documento é identificado a partir do CPF/CNPJ informado.
    /// </summary>
    [HttpPost]
    public async Task<Created<ClienteResponse>> AdicionarAsync(ClienteCreateRequest request, CancellationToken cancellationToken)
    {
        var input = new CadastrarClienteInput(request.Nome, request.Documento, request.Email, request.Telefone);
        var cliente = await cadastrarCliente.ExecutarAsync(input, cancellationToken);
        return TypedResults.Created(Url.Action(nameof(ObterPorIdAsync), new { id = cliente.IdCliente }), ClientePresenter.ParaResponse(cliente));
    }

    /// <summary>
    /// Atualiza nome, e-mail e telefone de um cliente. O documento não pode ser alterado.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<Results<Ok<ClienteResponse>, NotFound<string>>> AtualizarAsync(int id, ClienteUpdateRequest request, CancellationToken cancellationToken)
    {
        var input = new AtualizarClienteInput(id, request.Nome, request.Email, request.Telefone);
        return await atualizarCliente.ExecutarAsync(input, cancellationToken) is { } cliente
            ? TypedResults.Ok(ClientePresenter.ParaResponse(cliente))
            : TypedResults.NotFound(clienteNaoEncontrado);
    }

    /// <summary>
    /// Remove um cliente.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<Results<NoContent, NotFound<string>>> DeletarAsync(int id, CancellationToken cancellationToken) =>
        await removerCliente.ExecutarAsync(id, cancellationToken)
            ? TypedResults.NoContent()
            : TypedResults.NotFound(clienteNaoEncontrado);
}
