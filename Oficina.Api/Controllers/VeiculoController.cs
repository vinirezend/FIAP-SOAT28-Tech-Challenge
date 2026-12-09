using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Oficina.Api.DTO.Veiculo;
using Oficina.Api.Presenters;
using Oficina.Application.UseCases.Veiculos.Dtos;
using Oficina.Application.UseCases.Veiculos.Interfaces;

namespace Oficina.Api.Controllers;

/// <summary>
/// Cadastro de veículos dos clientes.
/// </summary>
/// <remarks>
/// Cada action recebe via [FromServices] apenas o caso de uso que executa, em vez de o construtor
/// resolver todos os casos de uso a cada requisição.
/// </remarks>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class VeiculoController : ControllerBase
{
    private const string veiculoNaoEncontrado = "Veículo não encontrado.";

    /// <summary>
    /// Lista todos os veículos.
    /// </summary>
    [HttpGet]
    public async Task<Ok<IEnumerable<VeiculoResponse>>> ObterTodosAsync(
        [FromServices] IListarVeiculosUseCase listarVeiculos,
        CancellationToken cancellationToken) =>
        TypedResults.Ok((await listarVeiculos.ExecutarAsync(cancellationToken)).Select(VeiculoPresenter.ParaResponse));

    /// <summary>
    /// Obtém um veículo pelo id.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<Results<Ok<VeiculoResponse>, NotFound<string>>> ObterPorIdAsync(
        int id,
        [FromServices] IObterVeiculoPorIdUseCase obterVeiculoPorId,
        CancellationToken cancellationToken) =>
        await obterVeiculoPorId.ExecutarAsync(id, cancellationToken) is { } veiculo
            ? TypedResults.Ok(VeiculoPresenter.ParaResponse(veiculo))
            : TypedResults.NotFound(veiculoNaoEncontrado);

    /// <summary>
    /// Obtém um veículo pela placa.
    /// </summary>
    [HttpGet("placa/{placa}")]
    public async Task<Results<Ok<VeiculoResponse>, NotFound<string>>> ObterPorPlacaAsync(
        string placa,
        [FromServices] IObterVeiculoPorPlacaUseCase obterVeiculoPorPlaca,
        CancellationToken cancellationToken) =>
        await obterVeiculoPorPlaca.ExecutarAsync(placa, cancellationToken) is { } veiculo
            ? TypedResults.Ok(VeiculoPresenter.ParaResponse(veiculo))
            : TypedResults.NotFound(veiculoNaoEncontrado);

    /// <summary>
    /// Cadastra um novo veículo vinculado a um cliente.
    /// </summary>
    [HttpPost]
    public async Task<Created<VeiculoResponse>> AdicionarAsync(
        VeiculoRequest request,
        [FromServices] ICadastrarVeiculoUseCase cadastrarVeiculo,
        CancellationToken cancellationToken)
    {
        var input = new CadastrarVeiculoInput(
            IdCliente: request.IdCliente,
            Placa: request.Placa,
            Modelo: request.Modelo,
            Marca: request.Marca,
            Ano: request.Ano,
            IdTipoVeiculo: request.IdTipoVeiculo);

        var veiculo = await cadastrarVeiculo.ExecutarAsync(input, cancellationToken);
        return TypedResults.Created(Url.Action(nameof(ObterPorIdAsync), new { id = veiculo.IdVeiculo }), VeiculoPresenter.ParaResponse(veiculo));
    }

    /// <summary>
    /// Atualiza os dados de um veículo.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<Results<Ok<VeiculoResponse>, NotFound<string>>> AtualizarAsync(
        int id,
        VeiculoRequest request,
        [FromServices] IAtualizarVeiculoUseCase atualizarVeiculo,
        CancellationToken cancellationToken)
    {
        var input = new AtualizarVeiculoInput(
            IdVeiculo: id,
            IdCliente: request.IdCliente,
            Placa: request.Placa,
            Modelo: request.Modelo,
            Marca: request.Marca,
            Ano: request.Ano,
            IdTipoVeiculo: request.IdTipoVeiculo);

        return await atualizarVeiculo.ExecutarAsync(input, cancellationToken) is { } veiculo
            ? TypedResults.Ok(VeiculoPresenter.ParaResponse(veiculo))
            : TypedResults.NotFound(veiculoNaoEncontrado);
    }

    /// <summary>
    /// Remove um veículo.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<Results<NoContent, NotFound<string>>> RemoverAsync(
        int id,
        [FromServices] IRemoverVeiculoUseCase removerVeiculo,
        CancellationToken cancellationToken) =>
        await removerVeiculo.ExecutarAsync(id, cancellationToken)
            ? TypedResults.NoContent()
            : TypedResults.NotFound(veiculoNaoEncontrado);
}
