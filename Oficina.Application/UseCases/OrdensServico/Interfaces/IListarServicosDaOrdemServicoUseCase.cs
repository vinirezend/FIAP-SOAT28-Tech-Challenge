using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IListarServicosDaOrdemServicoUseCase
{
    /// <returns>Os serviços incluídos na OS, ou <c>null</c> se ela não existir.</returns>
    Task<IReadOnlyList<OrdemServicoServicoOutput>?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default);
}
