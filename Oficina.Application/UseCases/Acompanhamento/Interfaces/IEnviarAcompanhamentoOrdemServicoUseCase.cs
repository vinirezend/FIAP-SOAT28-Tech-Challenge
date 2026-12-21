using Oficina.Application.DTOs;

namespace Oficina.Application.UseCases.Acompanhamento.Interfaces;

public interface IEnviarAcompanhamentoOrdemServicoUseCase
{
    /// <returns>O link enviado ao cliente, ou <c>null</c> se a OS não existir.</returns>
    Task<LinkAssinadoOutput?> ExecutarAsync(int idOs, int? minutosValidade, CancellationToken cancellationToken = default);
}
