using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Oficina.Api.DTO.OrdemServico;
using Oficina.Api.Presenters;
using Oficina.Application.UseCases.OrdensServico.Interfaces;

namespace Oficina.Api.Controllers;

/// <summary>
/// Ordens de serviço: abertura, fluxo de status e itens (serviços e insumos) da OS.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class OrdemServicoController : ControllerBase
{
    private const string osNaoEncontrada = "Ordem de serviço não encontrada.";

    /// <summary>
    /// Lista todas as ordens de serviço.
    /// </summary>
    [HttpGet]
    public async Task<Ok<IEnumerable<OrdemServicoResponse>>> ObterTodosAsync(
        [FromServices] IListarOrdemServicoUseCase listarOrdemServicoUseCase,
        CancellationToken cancellationToken) =>
        TypedResults.Ok((await listarOrdemServicoUseCase.ExecutarAsync(cancellationToken)).Select(OrdemServicoPresenter.ParaResponse));

    /// <summary>
    /// Obtém uma ordem de serviço pelo id.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<Results<Ok<OrdemServicoResponse>, NotFound<string>>> ObterPorIdAsync(
        int id,
        [FromServices] IObterOrdemServicoPorIdUseCase obterOrdemServicoPorIdUseCase,
        CancellationToken cancellationToken) =>
        await obterOrdemServicoPorIdUseCase.ExecutarAsync(id, cancellationToken) is { } ordemServico
            ? TypedResults.Ok(OrdemServicoPresenter.ParaResponse(ordemServico))
            : TypedResults.NotFound(osNaoEncontrada);

    /// <summary>
    /// Lista as ordens de serviço de um veículo.
    /// </summary>
    [HttpGet("veiculo/{idVeiculo:int}")]
    public async Task<Ok<IEnumerable<OrdemServicoResponse>>> ObterPorVeiculoAsync(
        int idVeiculo,
        [FromServices] IListarOrdemServicoPorVeiculoUseCase listarOrdemServicoPorVeiculoUseCase,
        CancellationToken cancellationToken) =>
        TypedResults.Ok((await listarOrdemServicoPorVeiculoUseCase.ExecutarAsync(idVeiculo, cancellationToken)).Select(OrdemServicoPresenter.ParaResponse));

    /// <summary>
    /// Tempo médio de execução (de Em Execução até Finalizada) das OS finalizadas.
    /// Filtra opcionalmente pelo período de finalização (datas inclusivas) e por um serviço incluído na OS.
    /// Retorna 404 quando o serviço informado não existe.
    /// </summary>
    [HttpGet("tempo-medio-execucao")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<Results<Ok<TempoMedioExecucaoResponse>, NotFound<string>>> ObterTempoMedioExecucaoAsync(
        [FromQuery] DateOnly? dataInicio,
        [FromQuery] DateOnly? dataFim,
        [FromQuery] int? idServico,
        [FromServices] IObterTempoMedioExecucaoUseCase obterTempoMedioExecucaoUseCase,
        CancellationToken cancellationToken) =>
        await obterTempoMedioExecucaoUseCase.ExecutarAsync(dataInicio, dataFim, idServico, cancellationToken) is { } tempoMedio
            ? TypedResults.Ok(OrdemServicoPresenter.ParaResponse(tempoMedio))
            : TypedResults.NotFound("Não encontrado");

    /// <summary>
    /// Abre uma OS com status Recebida, registrada em nome do colaborador autenticado.
    /// </summary>
    [HttpPost]
    public async Task<Created<OrdemServicoResponse>> AdicionarAsync(
        OrdemServicoRequest request,
        [FromServices] ICadastrarOrdemServicoUseCase cadastrarOrdemServicoUseCase,
        CancellationToken cancellationToken)
    {
        var ordemServico = await cadastrarOrdemServicoUseCase.ExecutarAsync(request.IdVeiculo, cancellationToken);
        return TypedResults.Created(Url.Action(nameof(ObterPorIdAsync), new { id = ordemServico.IdOs }), OrdemServicoPresenter.ParaResponse(ordemServico));
    }

    /// <summary>
    /// Altera o veículo vinculado à OS.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<Results<Ok<OrdemServicoResponse>, NotFound<string>>> AtualizarAsync(
        int id,
        OrdemServicoRequest request,
        [FromServices] IAtualizarOrdemServicoUseCase atualizarOrdemServicoUseCase,
        CancellationToken cancellationToken) =>
        await atualizarOrdemServicoUseCase.ExecutarAsync(id, request.IdVeiculo, cancellationToken) is { } ordemServico
            ? TypedResults.Ok(OrdemServicoPresenter.ParaResponse(ordemServico))
            : TypedResults.NotFound(osNaoEncontrada);

    /// <summary>
    /// Histórico de status da OS, com data e colaborador de cada mudança.
    /// </summary>
    [HttpGet("{id:int}/status")]
    public async Task<Results<Ok<IEnumerable<OrdemServicoStatusResponse>>, NotFound<string>>> ObterHistoricoStatusAsync(
        int id,
        [FromServices] IObterHistoricoStatusOrdemServicoUseCase obterHistoricoStatusUseCase,
        CancellationToken cancellationToken) =>
        await obterHistoricoStatusUseCase.ExecutarAsync(id, cancellationToken) is { } historico
            ? TypedResults.Ok(historico.Select(OrdemServicoPresenter.ParaResponse))
            : TypedResults.NotFound(osNaoEncontrada);

    /// <summary>
    /// Avança a OS para o próximo status do fluxo, registrado em nome do colaborador autenticado.
    /// </summary>
    [HttpPost("{id:int}/status")]
    public async Task<Results<Ok<OrdemServicoResponse>, NotFound<string>>> AlterarStatusAsync(
        int id,
        AlterarStatusRequest request,
        [FromServices] IAlterarStatusOrdemServicoUseCase alterarStatusOrdemServicoUseCase,
        CancellationToken cancellationToken) =>
        await alterarStatusOrdemServicoUseCase.ExecutarAsync(id, request.IdStatus, cancellationToken) is { } ordemServico
            ? TypedResults.Ok(OrdemServicoPresenter.ParaResponse(ordemServico))
            : TypedResults.NotFound(osNaoEncontrada);

    /// <summary>
    /// Lista os serviços incluídos na OS.
    /// </summary>
    [HttpGet("{id:int}/servicos")]
    public async Task<Results<Ok<IEnumerable<OrdemServicoServicoResponse>>, NotFound<string>>> ObterServicosAsync(
        int id,
        [FromServices] IListarServicosDaOrdemServicoUseCase listarServicosUseCase,
        CancellationToken cancellationToken) =>
        await listarServicosUseCase.ExecutarAsync(id, cancellationToken) is { } servicos
            ? TypedResults.Ok(servicos.Select(OrdemServicoPresenter.ParaResponse))
            : TypedResults.NotFound(osNaoEncontrada);

    /// <summary>
    /// Inclui um serviço na OS com a quantidade informada.
    /// </summary>
    [HttpPost("{id:int}/servicos")]
    public async Task<Results<Created<OrdemServicoServicoResponse>, NotFound<string>>> AdicionarServicoAsync(
        int id,
        AdicionarServicoRequest request,
        [FromServices] IAdicionarServicoNaOrdemServicoUseCase adicionarServicoUseCase,
        CancellationToken cancellationToken) =>
        await adicionarServicoUseCase.ExecutarAsync(id, request.IdServico, request.Quantidade, cancellationToken) is { } servico
            ? TypedResults.Created(Url.Action(nameof(ObterServicosAsync), new { id }), OrdemServicoPresenter.ParaResponse(servico))
            : TypedResults.NotFound(osNaoEncontrada);

    /// <summary>
    /// Altera a quantidade de um serviço da OS.
    /// </summary>
    [HttpPut("{id:int}/servicos/{idOsServico:int}")]
    public async Task<Results<Ok<OrdemServicoServicoResponse>, NotFound<string>>> AlterarQuantidadeServicoAsync(
        int id,
        int idOsServico,
        AlterarQuantidadeServicoRequest request,
        [FromServices] IAlterarQuantidadeServicoDaOrdemServicoUseCase alterarQuantidadeServicoUseCase,
        CancellationToken cancellationToken) =>
        await alterarQuantidadeServicoUseCase.ExecutarAsync(id, idOsServico, request.Quantidade, cancellationToken) is { } servico
            ? TypedResults.Ok(OrdemServicoPresenter.ParaResponse(servico))
            : TypedResults.NotFound(osNaoEncontrada);

    /// <summary>
    /// Remove um serviço da OS.
    /// </summary>
    [HttpDelete("{id:int}/servicos/{idOsServico:int}")]
    public async Task<NoContent> RemoverServicoAsync(
        int id,
        int idOsServico,
        [FromServices] IRemoverServicoDaOrdemServicoUseCase removerServicoUseCase,
        CancellationToken cancellationToken)
    {
        await removerServicoUseCase.ExecutarAsync(id, idOsServico, cancellationToken);
        return TypedResults.NoContent();
    }

    /// <summary>
    /// Lista os insumos incluídos na OS.
    /// </summary>
    [HttpGet("{id:int}/insumos")]
    public async Task<Results<Ok<IEnumerable<OrdemServicoInsumoResponse>>, NotFound<string>>> ObterInsumosAsync(
        int id,
        [FromServices] IListarInsumosDaOrdemServicoUseCase listarInsumosUseCase,
        CancellationToken cancellationToken) =>
        await listarInsumosUseCase.ExecutarAsync(id, cancellationToken) is { } insumos
            ? TypedResults.Ok(insumos.Select(OrdemServicoPresenter.ParaResponse))
            : TypedResults.NotFound(osNaoEncontrada);

    /// <summary>
    /// Inclui um insumo na OS com a quantidade informada.
    /// </summary>
    [HttpPost("{id:int}/insumos")]
    public async Task<Results<Created<OrdemServicoInsumoResponse>, NotFound<string>>> AdicionarInsumoAsync(
        int id,
        AdicionarInsumoRequest request,
        [FromServices] IAdicionarInsumoNaOrdemServicoUseCase adicionarInsumoUseCase,
        CancellationToken cancellationToken) =>
        await adicionarInsumoUseCase.ExecutarAsync(id, request.IdInsumo, request.Quantidade, cancellationToken) is { } insumo
            ? TypedResults.Created(Url.Action(nameof(ObterInsumosAsync), new { id }), OrdemServicoPresenter.ParaResponse(insumo))
            : TypedResults.NotFound(osNaoEncontrada);

    /// <summary>
    /// Altera a quantidade de um insumo da OS.
    /// </summary>
    [HttpPut("{id:int}/insumos/{idOsInsumo:int}")]
    public async Task<Results<Ok<OrdemServicoInsumoResponse>, NotFound<string>>> AlterarQuantidadeInsumoAsync(
        int id,
        int idOsInsumo,
        AlterarQuantidadeInsumoRequest request,
        [FromServices] IAlterarQuantidadeInsumoDaOrdemServicoUseCase alterarQuantidadeInsumoUseCase,
        CancellationToken cancellationToken) =>
        await alterarQuantidadeInsumoUseCase.ExecutarAsync(id, idOsInsumo, request.Quantidade, cancellationToken) is { } insumo
            ? TypedResults.Ok(OrdemServicoPresenter.ParaResponse(insumo))
            : TypedResults.NotFound(osNaoEncontrada);

    /// <summary>
    /// Remove um insumo da OS.
    /// </summary>
    [HttpDelete("{id:int}/insumos/{idOsInsumo:int}")]
    public async Task<NoContent> RemoverInsumoAsync(
        int id,
        int idOsInsumo,
        [FromServices] IRemoverInsumoDaOrdemServicoUseCase removerInsumoUseCase,
        CancellationToken cancellationToken)
    {
        await removerInsumoUseCase.ExecutarAsync(id, idOsInsumo, cancellationToken);
        return TypedResults.NoContent();
    }

    /// <summary>
    /// Remove uma ordem de serviço. Retorna 409 quando o status da OS não permite a remoção.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<Results<NoContent, NotFound<string>, ProblemHttpResult>> DeletarAsync(
        int id,
        [FromServices] IRemoverOrdemServicoUseCase removerOrdemServicoUseCase,
        CancellationToken cancellationToken)
    {
        try
        {
            return await removerOrdemServicoUseCase.ExecutarAsync(id, cancellationToken)
                ? TypedResults.NoContent()
                : TypedResults.NotFound(osNaoEncontrada);
        }
        catch (InvalidOperationException ex)
        {
            return TypedResults.Problem(ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }
}
