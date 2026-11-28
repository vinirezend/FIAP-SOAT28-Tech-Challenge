using Oficina.Api.DTO.AcompanhamentoOrdemServico;
using Oficina.Application.UseCases.Acompanhamento.Dtos;

namespace Oficina.Api.Presenters;

/// <summary>
/// Converte o andamento da OS no formato exposto pela API. O e-mail do cliente não é exposto.
/// </summary>
public static class AcompanhamentoOrdemServicoPresenter
{
    public static AcompanhamentoOrdemServicoResponse ParaResponse(AcompanhamentoOrdemServicoOutput output) => new()
    {
        IdOs = output.IdOs,
        IdStatus = output.IdStatus,
        Status = output.Status,
        DescricaoStatus = output.DescricaoStatus,
        ClienteNome = output.ClienteNome,
        Placa = output.Placa,
        Marca = output.Marca,
        Modelo = output.Modelo,
        Ano = output.Ano,
        DataInicio = output.DataInicio,
        DataFim = output.DataFim,
        ValorTotal = output.ValorTotal,
        Etapas = output.Etapas.Select(ParaResponse)
    };

    private static AcompanhamentoOrdemServicoEtapaResponse ParaResponse(AcompanhamentoOrdemServicoEtapaOutput etapa) => new()
    {
        IdStatus = etapa.IdStatus,
        Nome = etapa.Nome,
        Situacao = etapa.Situacao.ToString(),
        Data = etapa.Data
    };
}
