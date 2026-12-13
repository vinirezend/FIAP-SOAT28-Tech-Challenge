namespace Oficina.Application.UseCases.Insumos.Interfaces;

public interface IRemoverInsumoUseCase
{
    /// <returns><c>true</c> se o insumo foi removido; <c>false</c> se ele não existir.</returns>
    Task<bool> ExecutarAsync(int idInsumo, CancellationToken cancellationToken = default);
}
