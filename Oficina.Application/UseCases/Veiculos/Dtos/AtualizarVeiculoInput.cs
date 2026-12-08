namespace Oficina.Application.UseCases.Veiculos.Dtos;

/// <summary>
/// Atualizar um veículo existente
/// </summary>
/// <param name="IdVeiculo"></param>
/// <param name="IdCliente"></param>
/// <param name="Placa"></param>
/// <param name="Modelo"></param>
/// <param name="Marca"></param>
/// <param name="Ano"></param>
/// <param name="IdTipoVeiculo"></param>
public sealed record AtualizarVeiculoInput(
    int IdVeiculo,
    int IdCliente,
    string Placa,
    string Modelo,
    string Marca,
    int Ano,
    int IdTipoVeiculo
);

