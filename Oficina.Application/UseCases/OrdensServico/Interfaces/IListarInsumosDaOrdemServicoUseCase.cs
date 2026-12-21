using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IListarInsumosDaOrdemServicoUseCase
{
    /// <returns>Os insumos incluídos na OS, ou <c>null</c> se ela não existir.</returns>
    Task<IReadOnlyList<OrdemServicoInsumoOutput>?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default);
}
