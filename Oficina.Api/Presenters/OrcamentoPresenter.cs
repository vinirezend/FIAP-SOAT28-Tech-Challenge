using Oficina.Api.DTO.Orcamento;
using Oficina.Application.UseCases.Orcamentos.Dtos;

namespace Oficina.Api.Presenters;

/// <summary>
/// Converte o orçamento da OS no formato exposto pela API.
/// </summary>
public static class OrcamentoPresenter
{
    public static OrcamentoResponse ParaResponse(OrcamentoOutput output) => new()
    {
        IdOs = output.IdOs,
        IdStatus = (int?)output.Status,
        Status = output.Status?.ToString(),
        ClienteNome = output.ClienteNome,
        ClienteEmail = output.ClienteEmail,
        Placa = output.Placa,
        Marca = output.Marca,
        Modelo = output.Modelo,
        Ano = output.Ano,
        Servicos = output.Servicos.Select(ParaResponse),
        Insumos = output.Insumos.Select(ParaResponse),
        ValorTotal = output.ValorTotal
    };

    private static OrcamentoItemResponse ParaResponse(OrcamentoItemOutput item) => new()
    {
        Nome = item.Nome,
        Quantidade = item.Quantidade,
        ValorUnitario = item.ValorUnitario,
        ValorTotal = item.ValorTotal
    };
}
