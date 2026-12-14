using Oficina.Application.UseCases.Insumos.Dtos;

namespace Oficina.Application.UseCases.Insumos.Interfaces;

public interface IListarInsumosUseCase
{
    /// <returns>Uma lista de todos os insumos.</returns>
    Task<IReadOnlyList<InsumoOutput>> ExecutarAsync(CancellationToken cancellationToken = default);
}
