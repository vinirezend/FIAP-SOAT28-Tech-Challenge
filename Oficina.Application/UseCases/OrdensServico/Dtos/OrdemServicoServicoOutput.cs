using Oficina.Domain.Entities;

namespace Oficina.Application.UseCases.OrdensServico.Dtos;

/// <summary>
/// Um serviço incluído na OS, com a quantidade e o valor cobrado no momento da inclusão.
/// </summary>
public sealed record OrdemServicoServicoOutput(
    int IdOsServico,
    int IdOs,
    int IdServico,
    int Quantidade,
    decimal ValorCobrado,
    decimal ValorTotal)
{
    public static OrdemServicoServicoOutput De(OrdemServicoServico item) => new(
        item.IdOsServico,
        item.IdOs,
        item.IdServico,
        item.Quantidade,
        item.ValorCobrado,
        item.ValorTotal);
}
