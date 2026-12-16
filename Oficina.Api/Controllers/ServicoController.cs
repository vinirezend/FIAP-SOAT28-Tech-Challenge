using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Oficina.Api.DTO.Servico;
using Oficina.Api.Presenters;
using Oficina.Application.UseCases.Servicos.Dtos;
using Oficina.Application.UseCases.Servicos.Interfaces;

namespace Oficina.Api.Controllers;

/// <summary>
/// Catálogo de serviços oferecidos pela oficina.
/// </summary>
/// <remarks>
/// Cada action recebe via [FromServices] apenas o caso de uso que executa, em vez de o construtor
/// resolver todos os casos de uso a cada requisição.
/// </remarks>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ServicoController : ControllerBase
{
    private const string servicoNaoEncontrado = "Serviço não encontrado.";

    /// <summary>
    /// Obtém um serviço pelo id.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<Results<Ok<ServicoResponse>, NotFound<string>>> ObterPorIdAsync(
        int id,
        [FromServices] IObterServicoPorIdUseCase obterServicoPorId,
        CancellationToken cancellationToken) =>
        await obterServicoPorId.ExecutarAsync(id, cancellationToken) is { } servico
            ? TypedResults.Ok(ServicoPresenter.ParaResponse(servico))
            : TypedResults.NotFound(servicoNaoEncontrado);

    /// <summary>
    /// Lista todos os serviços.
    /// </summary>
    [HttpGet]
    public async Task<Ok<IEnumerable<ServicoResponse>>> ObterTodosAsync(
        [FromServices] IListarServicosUseCase listarServicos,
        CancellationToken cancellationToken) =>
        TypedResults.Ok((await listarServicos.ExecutarAsync(cancellationToken)).Select(ServicoPresenter.ParaResponse));

    /// <summary>
    /// Pesquisa serviços pelo termo informado.
    /// </summary>
    [HttpGet("pesquisar/{termo}")]
    public async Task<Ok<IEnumerable<ServicoResponse>>> PesquisarAsync(
        string termo,
        [FromServices] IPesquisarServicoUseCase pesquisarServico,
        CancellationToken cancellationToken) =>
        TypedResults.Ok((await pesquisarServico.ExecutarAsync(termo, cancellationToken)).Select(ServicoPresenter.ParaResponse));

    /// <summary>
    /// Cadastra um novo serviço, já ativo.
    /// </summary>
    [HttpPost]
    public async Task<Created<ServicoResponse>> AdicionarAsync(
        ServicoCreateRequest request,
        [FromServices] ICadastrarServicoUseCase cadastrarServico,
        CancellationToken cancellationToken)
    {
        var input = new CadastrarServicoInput(
            Nome: request.Nome,
            Descricao: request.Descricao ?? string.Empty,
            ValorEstipulado: request.ValorEstipulado);

        var servico = await cadastrarServico.ExecutarAsync(input, cancellationToken);
        return TypedResults.Created(Url.Action(nameof(ObterPorIdAsync), new { id = servico.IdServico }), ServicoPresenter.ParaResponse(servico));
    }

    /// <summary>
    /// Atualiza os dados de um serviço, incluindo se está ativo.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<Results<Ok<ServicoResponse>, NotFound<string>>> AtualizarAsync(
        int id,
        ServicoUpdateRequest request,
        [FromServices] IAtualizarServicoUseCase atualizarServico,
        CancellationToken cancellationToken)
    {
        var input = new AtualizarServicoInput(
            IdServico: id,
            Nome: request.Nome,
            Descricao: request.Descricao ?? string.Empty,
            ValorEstipulado: request.ValorEstipulado,
            Ativo: request.Ativo);

        return await atualizarServico.ExecutarAsync(input, cancellationToken) is { } servico
            ? TypedResults.Ok(ServicoPresenter.ParaResponse(servico))
            : TypedResults.NotFound(servicoNaoEncontrado);
    }

    /// <summary>
    /// Remove um serviço.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<Results<NoContent, NotFound<string>>> DeletarAsync(
        int id,
        [FromServices] IRemoverServicoUseCase removerServico,
        CancellationToken cancellationToken) =>
        await removerServico.ExecutarAsync(id, cancellationToken)
            ? TypedResults.NoContent()
            : TypedResults.NotFound(servicoNaoEncontrado);
}
