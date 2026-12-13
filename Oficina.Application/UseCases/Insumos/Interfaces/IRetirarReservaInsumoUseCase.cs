using Oficina.Application.UseCases.Insumos.Dtos;

namespace Oficina.Application.UseCases.Insumos.Interfaces;

public interface IRetirarReservaInsumoUseCase
{
    /// <returns>O insumo após a liberação da reserva.</returns>
    Task<InsumoOutput> ExecutarAsync(int idInsumo, int quantidade, CancellationToken cancellationToken = default);
}
