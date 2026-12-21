using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IObterHistoricoStatusOrdemServicoUseCase
{
    /// <returns>O histórico de status da OS, com data e colaborador de cada mudança, ou <c>null</c> se ela não existir.</returns>
    Task<IReadOnlyList<OrdemServicoStatusOutput>?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default);
}
