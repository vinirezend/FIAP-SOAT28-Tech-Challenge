using Oficina.Application.UseCases.Orcamentos.Dtos;

namespace Oficina.Application.UseCases.Orcamentos.Interfaces;

public interface IRecusarOrcamentoUseCase
{
    /// <summary>Cliente recusa o orçamento: libera os insumos reservados e finaliza a OS sem execução.</summary>
    /// <returns>A OS atualizada, ou <c>null</c> se ela não existir.</returns>
    Task<OrcamentoRespostaOutput?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default);
}
