using Oficina.Application.UseCases.Insumos.Dtos;
using Oficina.Application.UseCases.Insumos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Insumos;

/// <summary>
/// Reserva a quantidade informada do insumo.
/// </summary>
public sealed class AdicionarReservaInsumoUseCase(IInsumoRepository insumoRepository) : IAdicionarReservaInsumoUseCase
{
    public async Task<InsumoOutput> ExecutarAsync(int idInsumo, int quantidade, CancellationToken cancellationToken = default)
    {
        var insumo = await insumoRepository.AdicionarReservaAsync(idInsumo, quantidade, cancellationToken);
        return InsumoOutput.De(insumo);
    }
}