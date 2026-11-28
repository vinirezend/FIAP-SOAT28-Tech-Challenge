using Oficina.Application.UseCases.Acompanhamento.Dtos;

namespace Oficina.Application.UseCases.Acompanhamento.Interfaces;

public interface IObterAcompanhamentoOrdemServicoUseCase
{
    /// <returns>O andamento da OS, ou <c>null</c> se a OS não existir.</returns>
    Task<AcompanhamentoOrdemServicoOutput?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default);
}
