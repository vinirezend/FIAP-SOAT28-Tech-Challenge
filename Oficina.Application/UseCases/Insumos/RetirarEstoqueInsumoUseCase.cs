using Oficina.Application.UseCases.Insumos.Dtos;
using Oficina.Application.UseCases.Insumos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Insumos;

/// <summary>
/// Dá baixa da quantidade informada no estoque do insumo.
/// </summary>
public sealed class RetirarEstoqueInsumoUseCase(IInsumoRepository insumoRepository) : IRetirarEstoqueInsumoUseCase
{
    public async Task<InsumoOutput> ExecutarAsync(int idInsumo, int quantidade, CancellationToken cancellationToken = default)
    {
        var insumo = await insumoRepository.RetirarEstoqueAsync(idInsumo, quantidade, cancellationToken);
        return InsumoOutput.De(insumo);
    }
}
