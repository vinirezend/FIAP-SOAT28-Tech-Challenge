using Oficina.Api.DTO.OrdemServico;
using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Api.Presenters;

public static class OrdemServicoPresenter
{
    public static OrdemServicoResponse ParaResponse(OrdemServicoOutput output) => new()
    {
        IdOs = output.IdOs,
        IdVeiculo = output.IdVeiculo,
        DataInicio = output.DataInicio,
        DataFim = output.DataFim,
        Valor = output.Valor,
        IdStatus = (int?)output.Status,
        Status = output.Status?.ToString()
    };

    public static OrdemServicoStatusResponse ParaResponse(OrdemServicoStatusOutput output) => new()
    {
        IdOsStatus = output.IdOsStatus,
        IdStatus = (int)output.Status,
        Status = output.Status.ToString(),
        IdColaborador = output.IdColaborador,
        DataInclusao = output.DataInclusao
    };

    public static TempoMedioExecucaoResponse ParaResponse(TempoMedioExecucaoOutput output) => new()
    {
        QuantidadeOrdens = output.QuantidadeOrdens,
        TempoMedio = output.TempoMedio,
        TempoMedioEmHoras = output.TempoMedio is { } tempo ? Math.Round(tempo.TotalHours, 2) : null
    };

    public static OrdemServicoServicoResponse ParaResponse(OrdemServicoServicoOutput output) => new()
    {
        IdOsServico = output.IdOsServico,
        IdOs = output.IdOs,
        IdServico = output.IdServico,
        Quantidade = output.Quantidade,
        ValorCobrado = output.ValorCobrado,
        ValorTotal = output.ValorTotal
    };

    public static OrdemServicoInsumoResponse ParaResponse(OrdemServicoInsumoOutput output) => new()
    {
        IdOsInsumo = output.IdOsInsumo,
        IdOs = output.IdOs,
        IdInsumo = output.IdInsumo,
        Quantidade = output.Quantidade,
        ValorCobrado = output.ValorCobrado,
        ValorTotal = output.ValorTotal
    };
}
