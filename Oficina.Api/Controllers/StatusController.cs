using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Oficina.Api.DTO.Status;
using Oficina.Api.Presenters;
using Oficina.Application.UseCases.StatusOS.Interfaces;

namespace Oficina.Api.Controllers;

/// <summary>
/// Status possíveis de uma OS. Lista fixa (carga inicial): somente consulta.
/// </summary>
/// <remarks>
/// Cada action recebe via [FromServices] apenas o caso de uso que executa.
/// </remarks>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class StatusController : ControllerBase
{
    private const string statusNaoEncontrado = "status não encontrado.";

    /// <summary>
    /// Lista todos os status de OS.
    /// </summary>
    [HttpGet]
    public async Task<Ok<IEnumerable<StatusResponse>>> ObterTodosAsync(
        [FromServices] IListarStatusUseCase listarStatus,
        CancellationToken cancellationToken) =>
        TypedResults.Ok((await listarStatus.ExecutarAsync(cancellationToken)).Select(StatusPresenter.ParaResponse));

    /// <summary>
    /// Obtém um status pelo id.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<Results<Ok<StatusResponse>, NotFound<string>>> ObterPorIdAsync(
        int id,
        [FromServices] IObterStatusPorIdUseCase obterStatusPorId,
        CancellationToken cancellationToken) =>
        await obterStatusPorId.ExecutarAsync(id, cancellationToken) is { } status
            ? TypedResults.Ok(StatusPresenter.ParaResponse(status))
            : TypedResults.NotFound(statusNaoEncontrado);
}
