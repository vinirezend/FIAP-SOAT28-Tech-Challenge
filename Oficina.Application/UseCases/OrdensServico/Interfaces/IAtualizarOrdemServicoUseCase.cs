using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IAtualizarOrdemServicoUseCase
{
    /// <summary>Altera o veículo vinculado à OS.</summary>
    /// <returns>A OS atualizada, ou <c>null</c> se ela não existir.</returns>
    Task<OrdemServicoOutput?> ExecutarAsync(int idOs, int idVeiculo, CancellationToken cancellationToken = default);
}
