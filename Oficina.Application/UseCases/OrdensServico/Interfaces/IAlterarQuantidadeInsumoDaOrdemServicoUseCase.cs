using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IAlterarQuantidadeInsumoDaOrdemServicoUseCase
{
    /// <summary>Ajusta a reserva de estoque pela diferença entre a quantidade nova e a anterior.</summary>
    /// <returns>O item atualizado, ou <c>null</c> se a OS ou o item não existirem.</returns>
    Task<OrdemServicoInsumoOutput?> ExecutarAsync(int idOs, int idOsInsumo, int quantidade, CancellationToken cancellationToken = default);
}
