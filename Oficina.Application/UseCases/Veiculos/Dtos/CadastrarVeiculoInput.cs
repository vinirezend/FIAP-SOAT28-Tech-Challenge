namespace Oficina.Application.UseCases.Veiculos.Dtos;
/// <summary>
/// Cadastrar um novo veículo
/// </summary>
/// <param name="IdCliente"></param>
/// <param name="Placa"></param>
/// <param name="Modelo"></param>
/// <param name="Marca"></param>
/// <param name="Ano"></param>
/// <param name="IdTipoVeiculo"></param>
public sealed record CadastrarVeiculoInput(
        int IdCliente,
        string Placa,
        string Modelo,
        string Marca,
        int Ano,
        int IdTipoVeiculo
    );
