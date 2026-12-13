using Oficina.Application.UseCases.Insumos.Dtos;
using Oficina.Application.UseCases.Insumos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Insumos;

/// <summary>
/// Libera a quantidade informada da reserva do insumo.
/// </summary>
public sealed class RetirarReservaInsumoUseCase(IInsumoRepository insumoRepository) : IRetirarReservaInsumoUseCase
    {
        public async Task<InsumoOutput> ExecutarAsync(int idInsumo, int quantidade, CancellationToken cancellationToken = default)
        {
            var insumo = await insumoRepository.RetirarReservaAsync(idInsumo, quantidade, cancellationToken);
            return InsumoOutput.De(insumo);
        }
    }
