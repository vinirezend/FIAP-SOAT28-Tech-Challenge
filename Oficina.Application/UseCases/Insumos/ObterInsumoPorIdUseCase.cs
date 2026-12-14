using Oficina.Application.UseCases.Insumos.Dtos;
using Oficina.Application.UseCases.Insumos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Insumos;

/// <summary>
/// Obtém um insumo pelo seu ID. Retorna null se o insumo não for encontrado.
/// </summary>
public sealed class ObterInsumoPorIdUseCase(IInsumoRepository insumoRepository) : IObterInsumoPorIdUseCase
{
    public async Task<InsumoOutput?> ExecutarAsync(int idInsumo, CancellationToken cancellationToken = default)
    {
        var insumo = await insumoRepository.ObterPorIdAsync(idInsumo, cancellationToken);
        if (insumo == null)
            return null;

        return InsumoOutput.De(insumo);
    }
}
