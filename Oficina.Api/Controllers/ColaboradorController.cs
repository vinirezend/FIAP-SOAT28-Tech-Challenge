using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Oficina.Api.DTO.Colaborador;
using Oficina.Api.Presenters;
using Oficina.Application.UseCases.Colaboradores.Dtos;
using Oficina.Application.UseCases.Colaboradores.Interfaces;

namespace Oficina.Api.Controllers;

/// <summary>
/// Cadastro de colaboradores da oficina e vínculo com departamento e usuário de acesso.
/// </summary>
/// <remarks>
/// Cada action recebe via [FromServices] apenas o caso de uso que executa, em vez de o construtor
/// resolver todos os casos de uso a cada requisição.
/// </remarks>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ColaboradorController : ControllerBase
{
    private const string colaboradorNaoEncontrado = "Colaborador não encontrado.";

    /// <summary>
    /// Lista todos os colaboradores.
    /// </summary>
    [HttpGet]
    public async Task<Ok<IEnumerable<ColaboradorResponse>>> ObterTodosAsync(
        [FromServices] IListarColaboradoresUseCase listarColaboradores,
        CancellationToken cancellationToken) =>
        TypedResults.Ok((await listarColaboradores.ExecutarAsync(cancellationToken)).Select(ColaboradorPresenter.ParaResponse));

    /// <summary>
    /// Obtém um colaborador pelo id.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<Results<Ok<ColaboradorResponse>, NotFound<string>>> ObterPorIdAsync(
        int id,
        [FromServices] IObterColaboradorPorIdUseCase obterColaboradorPorId,
        CancellationToken cancellationToken) =>
        await obterColaboradorPorId.ExecutarAsync(id, cancellationToken) is { } colaborador
            ? TypedResults.Ok(ColaboradorPresenter.ParaResponse(colaborador))
            : TypedResults.NotFound(colaboradorNaoEncontrado);

    /// <summary>
    /// Cadastra um novo colaborador.
    /// </summary>
    [HttpPost]
    public async Task<Created<ColaboradorResponse>> AdicionarAsync(
        ColaboradorCreateRequest request,
        [FromServices] ICadastrarColaboradorUseCase cadastrarColaborador,
        CancellationToken cancellationToken)
    {
        var input = new CadastrarColaboradorInput(
            request.Nome, request.Cpf, request.Email, request.IdDepartamento, request.IdUsuario);
        var colaborador = await cadastrarColaborador.ExecutarAsync(input, cancellationToken);
        return TypedResults.Created(Url.Action(nameof(ObterPorIdAsync), new { id = colaborador.IdColaborador }), ColaboradorPresenter.ParaResponse(colaborador));
    }

    /// <summary>
    /// Atualiza os dados de um colaborador. O CPF não pode ser alterado.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<Results<Ok<ColaboradorResponse>, NotFound<string>>> AtualizarAsync(
        int id,
        ColaboradorUpdateRequest request,
        [FromServices] IAtualizarColaboradorUseCase atualizarColaborador,
        CancellationToken cancellationToken)
    {
        var input = new AtualizarColaboradorInput(
            id, request.Nome, request.Email, request.IdDepartamento, request.IdUsuario, request.Ativo);
        return await atualizarColaborador.ExecutarAsync(input, cancellationToken) is { } colaborador
            ? TypedResults.Ok(ColaboradorPresenter.ParaResponse(colaborador))
            : TypedResults.NotFound(colaboradorNaoEncontrado);
    }

    /// <summary>
    /// Remove um colaborador. Retorna 409 quando há registros vinculados que impedem a remoção.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<Results<NoContent, NotFound<string>, ProblemHttpResult>> DeletarAsync(
        int id,
        [FromServices] IRemoverColaboradorUseCase removerColaborador,
        CancellationToken cancellationToken)
    {
        try
        {
            return await removerColaborador.ExecutarAsync(id, cancellationToken)
                ? TypedResults.NoContent()
                : TypedResults.NotFound(colaboradorNaoEncontrado);
        }
        catch (InvalidOperationException ex)
        {
            return TypedResults.Problem(ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }
}
