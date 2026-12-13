namespace Oficina.Application.UseCases.Insumos.Dtos;
/// <summary>
/// Atualizar um insumo existente.
/// </summary>
/// <param name="IdInsumo"></param>
/// <param name="Nome"></param>
/// <param name="Descricao"></param>
/// <param name="ValorUnitario"></param>
/// <param name="Ativo"></param>
/// <param name="QuantidadeEstoque"></param>
/// <param name="QuantidadeReservada"></param>
public sealed record AtualizarInsumoInput(
    int IdInsumo,
    string Nome,
    string Descricao,
    decimal ValorUnitario,
    bool Ativo,
    int QuantidadeEstoque,
    int QuantidadeReservada
);



