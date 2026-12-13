using Oficina.Application.UseCases.Insumos.Dtos;
using Oficina.Api.DTO.Insumo;

namespace Oficina.Api.Presenters;

/// <summary>
/// Converte a saída dos casos de uso de insumo no formato exposto pela API.
/// </summary>
public static class InsumoPresenter
{
    public static InsumoResponse ParaResponse(InsumoOutput output) => new()
    {
        IdInsumo = output.IdInsumo,
        Nome = output.Nome,
        Descricao = output.Descricao,
        ValorUnitario = output.ValorUnitario,
        Ativo = output.Ativo,
        QuantidadeEstoque = output.QuantidadeEstoque,
        QuantidadeReservada = output.QuantidadeReservada
    };

    public static InsumoQuantidadeResponse ParaQuantidadeResponse(InsumoOutput output) => new()
    {
        Nome = output.Nome,
        QuantidadeEstoque = output.QuantidadeEstoque,
        QuantidadeReservada = output.QuantidadeReservada
    };
}