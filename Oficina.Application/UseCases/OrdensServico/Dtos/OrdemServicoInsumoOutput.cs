using Oficina.Domain.Entities;

namespace Oficina.Application.UseCases.OrdensServico.Dtos;

/// <summary>
/// Um insumo incluído na OS, com a quantidade e o valor cobrado no momento da inclusão.
/// </summary>
public sealed record OrdemServicoInsumoOutput(
    int IdOsInsumo,
    int IdOs,
    int IdInsumo,
    int Quantidade,
    decimal ValorCobrado,
    decimal ValorTotal)
{
    public static OrdemServicoInsumoOutput De(OrdemServicoInsumo item) => new(
        item.IdOsInsumo,
        item.IdOs,
        item.IdInsumo,
        item.Quantidade,
        item.ValorCobrado,
        item.ValorTotal);
}
