using Oficina.Application.UseCases.Orcamentos.Dtos;

namespace Oficina.Application.UseCases.Orcamentos.Interfaces;

public interface IObterOrcamentoUseCase
{
    /// <returns>O orçamento da OS, com cliente, veículo, itens e total, ou <c>null</c> se a OS não existir.</returns>
    Task<OrcamentoOutput?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default);
}
