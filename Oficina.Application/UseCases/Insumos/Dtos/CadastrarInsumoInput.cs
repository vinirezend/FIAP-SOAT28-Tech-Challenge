namespace Oficina.Application.UseCases.Insumos.Dtos;
/// <summary>
/// Cadastrar um novo insumo.
/// </summary>
/// <param name="Nome"></param>
/// <param name="Descricao"></param>
/// <param name="ValorUnitario"></param>
/// <param name="QuantidadeEstoque"></param>
public sealed record CadastrarInsumoInput(
        string Nome,
        string Descricao,
        decimal ValorUnitario,
        int QuantidadeEstoque
);
