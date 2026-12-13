using Oficina.Application.UseCases.Insumos.Dtos;

namespace Oficina.Application.UseCases.Insumos.Interfaces;

public interface IAtualizarInsumoUseCase
{
    /// <returns>O insumo atualizado, ou <c>null</c> se ele não existir.</returns>
    Task<InsumoOutput?> ExecutarAsync(AtualizarInsumoInput input, CancellationToken cancellationToken = default);
}
