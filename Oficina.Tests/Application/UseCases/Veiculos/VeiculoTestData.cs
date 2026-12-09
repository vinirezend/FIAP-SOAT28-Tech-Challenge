using Oficina.Domain.Entities;
using Oficina.Domain.Enum;

namespace Oficina.Application.Tests.UseCases.Veiculos;

/// <summary>
/// Valores válidos e entidades prontas para os testes dos casos de uso de veículo.
/// </summary>
internal static class VeiculoTestData
{
    public const string Placa = "ABC1D23";
    public const string OutraPlaca = "XYZ9K88";
    public const string PlacaInvalida = "123";
    public const int IdCliente = 1;
    public const string Modelo = "Gol";
    public const string Marca = "Volkswagen";
    public const int Ano = 2020;
    public const int IdTipoVeiculo = 1;

    public static Veiculo CriarEntidade(string modelo = Modelo) =>
        Veiculo.Criar(
            IdCliente,
            Domain.ValueObjects.Placa.Criar(Placa),
            modelo,
            Marca,
            Ano,
            (TipoVeiculo)IdTipoVeiculo);
}
