using Oficina.Application.UseCases.Insumos.Dtos;

namespace Oficina.Application.UseCases.Insumos.Interfaces;

public interface IObterInsumoPorIdUseCase
{
    /// <returns>O insumo correspondente ao ID, ou <c>null</c> se não encontrado.</returns>
    Task<InsumoOutput?> ExecutarAsync(int idInsumo, CancellationToken cancellationToken = default);
}
