using Oficina.Application.UseCases.Orcamentos.Dtos;

namespace Oficina.Application.UseCases.Orcamentos.Interfaces;

public interface IAprovarOrcamentoUseCase
{
    /// <summary>Cliente aprova o orçamento: a OS vai para Em execução.</summary>
    /// <returns>A OS atualizada, ou <c>null</c> se ela não existir.</returns>
    Task<OrcamentoRespostaOutput?> ExecutarAsync(int idOs, CancellationToken cancellationToken = default);
}
