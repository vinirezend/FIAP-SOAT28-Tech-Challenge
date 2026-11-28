using Oficina.Api.DTO.AcompanhamentoOrdemServico;
using Oficina.Application.Templates;
using Oficina.Application.UseCases.Acompanhamento.Dtos;

namespace Oficina.Api.Presenters;

/// <summary>
/// Converte o andamento da OS no formato exposto pela API: é aqui que status e etapas ganham
/// nome e descrição para o cliente. O e-mail do cliente não é exposto.
/// </summary>
public static class AcompanhamentoOrdemServicoPresenter
{
    public static AcompanhamentoOrdemServicoResponse ParaResponse(AcompanhamentoOrdemServicoOutput output) => new()
    {
        IdOs = output.IdOs,
        IdStatus = (int?)output.Status,
        Status = output.Status is { } status ? TemplatesAcompanhamentoOrdemServico.NomeStatus(status) : null,
        DescricaoStatus = TemplatesAcompanhamentoOrdemServico.DescreverStatus(output),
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
        IdStatus = (int)etapa.Status,
        Nome = TemplatesAcompanhamentoOrdemServico.NomeStatus(etapa.Status),
        Situacao = etapa.Situacao.ToString(),
        Data = etapa.Data
    };
}
