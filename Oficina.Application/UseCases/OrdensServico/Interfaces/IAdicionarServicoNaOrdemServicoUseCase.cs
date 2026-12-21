using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IAdicionarServicoNaOrdemServicoUseCase
{
    /// <summary>Inclui um serviço na OS com a quantidade informada.</summary>
    /// <returns>O item incluído, ou <c>null</c> se a OS não existir.</returns>
    Task<OrdemServicoServicoOutput?> ExecutarAsync(int idOs, int idServico, int quantidade, CancellationToken cancellationToken = default);
}
