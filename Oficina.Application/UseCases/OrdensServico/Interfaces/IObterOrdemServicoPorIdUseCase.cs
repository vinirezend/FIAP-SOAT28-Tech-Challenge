using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IObterOrdemServicoPorIdUseCase
{
    /// <returns>A OS, ou <c>null</c> se ela não existir.</returns>
    Task<OrdemServicoOutput?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default);
}
