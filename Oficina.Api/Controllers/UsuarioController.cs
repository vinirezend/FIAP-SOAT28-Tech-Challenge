using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Oficina.Api.DTO.Usuario;
using Oficina.Api.Presenters;
using Oficina.Application.UseCases.Usuarios.Interfaces;

namespace Oficina.Api.Controllers;

/// <summary>
/// Consulta de usuários de acesso ao sistema.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    /// <summary>
    /// Obtém um usuário pelo id.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<Results<Ok<UsuarioResponse>, NotFound>> ObterAsync(
        int id,
        [FromServices] IObterUsuarioPorIdUseCase obterUsuarioPorIdUseCase,
        CancellationToken cancellationToken) =>
        await obterUsuarioPorIdUseCase.ExecutarAsync(id, cancellationToken) is { } usuario
            ? TypedResults.Ok(UsuarioPresenter.ParaResponse(usuario))
            : TypedResults.NotFound();
}
