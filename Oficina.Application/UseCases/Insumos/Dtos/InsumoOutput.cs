using Oficina.Domain.Entities;

namespace Oficina.Application.UseCases.Insumos.Dtos;
/// <summary>
/// Dados de saída dos casos de uso de um insumo. Não expõe a entidade diretamente.
/// </summary>
public sealed record InsumoOutput
(
        int IdInsumo,
        string Nome,
        string Descricao,
        decimal ValorUnitario,
        bool Ativo,
        int QuantidadeEstoque,
        int QuantidadeReservada
)
{
    public static InsumoOutput De(Insumo insumo) =>
        new InsumoOutput(
            insumo.IdInsumo,
            insumo.Nome,
            insumo.Descricao,
            insumo.ValorUnitario,
            insumo.Ativo,
            insumo.QuantidadeEstoque,
            insumo.QuantidadeReservada
        );
}
