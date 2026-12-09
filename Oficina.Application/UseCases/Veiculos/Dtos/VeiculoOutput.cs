using Oficina.Domain.Entities;

namespace Oficina.Application.UseCases.Veiculos.Dtos;
/// <summary>
/// Dados de saída dos casos de uso de veículo. Não expõe a entidade nem os value objects para fora da Application.
/// </summary>
public sealed record VeiculoOutput(
    int IdVeiculo,
    int IdCliente,
    string Placa,
    string Modelo,
    string Marca,
    int Ano,
    int IdTipoVeiculo
)
{
    public static VeiculoOutput De(Veiculo veiculo) => new(
            veiculo.IdVeiculo,
            veiculo.IdCliente,
            veiculo.Placa.Numero,
            veiculo.Modelo,
            veiculo.Marca,
            veiculo.Ano,
            (int)veiculo.IdTipoVeiculo
        );
}
