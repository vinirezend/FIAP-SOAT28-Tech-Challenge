using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Oficina.Api.DTO.Insumo;
using Oficina.Api.Presenters;
using Oficina.Application.UseCases.Insumos.Dtos;
using Oficina.Application.UseCases.Insumos.Interfaces;

namespace Oficina.Api.Controllers;

/// <summary>
/// Cadastro de insumos (peças e materiais) e controle de estoque e reserva.
/// </summary>
/// <remarks>
/// Cada action recebe via [FromServices] apenas o caso de uso que executa, em vez de o construtor
/// resolver todos os casos de uso a cada requisição.
/// </remarks>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class InsumoController : ControllerBase
{
    private const string insumoNaoEncontrado = "Insumo não encontrado.";

    /// <summary>
    /// Obtém um insumo pelo id.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<Results<Ok<InsumoResponse>, NotFound<string>>> ObterPorIdAsync(
        int id,
        [FromServices] IObterInsumoPorIdUseCase obterInsumoPorId,
        CancellationToken cancellationToken) =>
        await obterInsumoPorId.ExecutarAsync(id, cancellationToken) is { } insumo
            ? TypedResults.Ok(InsumoPresenter.ParaResponse(insumo))
            : TypedResults.NotFound(insumoNaoEncontrado);

    /// <summary>
    /// Lista todos os insumos.
    /// </summary>
    [HttpGet]
    public async Task<Ok<IEnumerable<InsumoResponse>>> ObterTodosAsync(
        [FromServices] IListarInsumosUseCase listarInsumos,
        CancellationToken cancellationToken) =>
        TypedResults.Ok((await listarInsumos.ExecutarAsync(cancellationToken)).Select(InsumoPresenter.ParaResponse));

    /// <summary>
    /// Pesquisa insumos pelo termo informado.
    /// </summary>
    [HttpGet("pesquisar/{termo}")]
    public async Task<Ok<IEnumerable<InsumoResponse>>> PesquisarAsync(
        string termo,
        [FromServices] IPesquisarInsumosUseCase pesquisarInsumos,
        CancellationToken cancellationToken) =>
        TypedResults.Ok((await pesquisarInsumos.ExecutarAsync(termo, cancellationToken)).Select(InsumoPresenter.ParaResponse));

    /// <summary>
    /// Cadastra um novo insumo com a quantidade inicial em estoque.
    /// </summary>
    [HttpPost]
    public async Task<Created<InsumoResponse>> AdicionarAsync(
        InsumoCreateRequest request,
        [FromServices] ICadastrarInsumoUseCase cadastrarInsumo,
        CancellationToken cancellationToken)
    {
        var input = new CadastrarInsumoInput(
            Nome: request.Nome,
            Descricao: request.Descricao ?? string.Empty,
            ValorUnitario: request.ValorUnitario,
            QuantidadeEstoque: request.QuantidadeEstoque);

        var insumo = await cadastrarInsumo.ExecutarAsync(input, cancellationToken);
        return TypedResults.Created(Url.Action(nameof(ObterPorIdAsync), new { id = insumo.IdInsumo }), InsumoPresenter.ParaResponse(insumo));
    }

    /// <summary>
    /// Atualiza os dados de um insumo, incluindo quantidades em estoque e reservada.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<Results<Ok<InsumoResponse>, NotFound<string>>> AtualizarAsync(
        int id,
        InsumoUpdateRequest request,
        [FromServices] IAtualizarInsumoUseCase atualizarInsumo,
        CancellationToken cancellationToken)
    {
        var input = new AtualizarInsumoInput(
            IdInsumo: id,
            Nome: request.Nome,
            Descricao: request.Descricao ?? string.Empty,
            ValorUnitario: request.ValorUnitario,
            Ativo: request.Ativo,
            QuantidadeEstoque: request.QuantidadeEstoque,
            QuantidadeReservada: request.QuantidadeReservada);

        return await atualizarInsumo.ExecutarAsync(input, cancellationToken) is { } insumo
            ? TypedResults.Ok(InsumoPresenter.ParaResponse(insumo))
            : TypedResults.NotFound(insumoNaoEncontrado);
    }

    /// <summary>
    /// Remove um insumo.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<Results<NoContent, NotFound<string>>> DeletarAsync(
        int id,
        [FromServices] IRemoverInsumoUseCase removerInsumo,
        CancellationToken cancellationToken) =>
        await removerInsumo.ExecutarAsync(id, cancellationToken)
            ? TypedResults.NoContent()
            : TypedResults.NotFound(insumoNaoEncontrado);

    /// <summary>
    /// Dá entrada da quantidade informada no estoque do insumo.
    /// </summary>
    [HttpPatch("{idInsumo:int}/adicionar-estoque/{quantidade:int}")]
    public async Task<Ok<InsumoQuantidadeResponse>> AdicionarEstoqueAsync(
        int idInsumo,
        int quantidade,
        [FromServices] IAdicionarEstoqueInsumoUseCase adicionarEstoque,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(InsumoPresenter.ParaQuantidadeResponse(await adicionarEstoque.ExecutarAsync(idInsumo, quantidade, cancellationToken)));

    /// <summary>
    /// Dá baixa da quantidade informada no estoque do insumo.
    /// </summary>
    [HttpPatch("{idInsumo:int}/retirar-estoque/{quantidade:int}")]
    public async Task<Ok<InsumoQuantidadeResponse>> RetirarEstoqueAsync(
        int idInsumo,
        int quantidade,
        [FromServices] IRetirarEstoqueInsumoUseCase retirarEstoque,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(InsumoPresenter.ParaQuantidadeResponse(await retirarEstoque.ExecutarAsync(idInsumo, quantidade, cancellationToken)));

    /// <summary>
    /// Reserva a quantidade informada do insumo.
    /// </summary>
    [HttpPatch("{idInsumo:int}/adicionar-reserva/{quantidade:int}")]
    public async Task<Ok<InsumoQuantidadeResponse>> AdicionarReservaAsync(
        int idInsumo,
        int quantidade,
        [FromServices] IAdicionarReservaInsumoUseCase adicionarReserva,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(InsumoPresenter.ParaQuantidadeResponse(await adicionarReserva.ExecutarAsync(idInsumo, quantidade, cancellationToken)));

    /// <summary>
    /// Libera a quantidade informada da reserva do insumo.
    /// </summary>
    [HttpPatch("{idInsumo:int}/retirar-reserva/{quantidade:int}")]
    public async Task<Ok<InsumoQuantidadeResponse>> RetirarReservaAsync(
        int idInsumo,
        int quantidade,
        [FromServices] IRetirarReservaInsumoUseCase retirarReserva,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(InsumoPresenter.ParaQuantidadeResponse(await retirarReserva.ExecutarAsync(idInsumo, quantidade, cancellationToken)));
}
