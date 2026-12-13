using Oficina.Application.UseCases.Insumos.Dtos;

namespace Oficina.Application.UseCases.Insumos.Interfaces;

public interface IAdicionarReservaInsumoUseCase
{
    /// <returns>O insumo após a reserva.</returns>
    Task<InsumoOutput> ExecutarAsync(int idInsumo, int quantidade, CancellationToken cancellationToken = default);
}
