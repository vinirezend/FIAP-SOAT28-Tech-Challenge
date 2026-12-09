using Oficina.Api.DTO.Veiculo;
using Oficina.Application.UseCases.Veiculos.Dtos;

namespace Oficina.Api.Presenters;

/// <summary>
/// Converte a saída dos casos de uso de veículo no formato exposto pela API.
/// </summary>
public static class VeiculoPresenter
{
    public static VeiculoResponse ParaResponse(VeiculoOutput output) => new()
    {
        IdVeiculo = output.IdVeiculo,
        IdCliente = output.IdCliente,
        Placa = output.Placa,
        Modelo = output.Modelo,
        Marca = output.Marca,
        Ano = output.Ano,
        IdTipoVeiculo = output.IdTipoVeiculo
    };
}
