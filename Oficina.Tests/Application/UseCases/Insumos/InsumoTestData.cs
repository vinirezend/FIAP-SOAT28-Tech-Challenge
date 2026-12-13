using Oficina.Domain.Entities;

namespace Oficina.Tests.Application.UseCases.Insumos;

/// <summary>
/// Valores válidos e entidades prontas para os testes dos casos de uso de insumo.
/// </summary>
internal static class InsumoTestData
{
    public const string Nome = "Óleo 5W30";
    public const string Descricao = "Óleo sintético 1L";
    public const decimal ValorUnitario = 45.90m;
    public const decimal ValorUnitarioInvalido = 0m;
    public const int QuantidadeEstoque = 10;

    public static Insumo CriarEntidade(string nome = Nome, int quantidadeEstoque = QuantidadeEstoque) =>
        Insumo.Criar(nome, Descricao, ValorUnitario, quantidadeEstoque);
}
