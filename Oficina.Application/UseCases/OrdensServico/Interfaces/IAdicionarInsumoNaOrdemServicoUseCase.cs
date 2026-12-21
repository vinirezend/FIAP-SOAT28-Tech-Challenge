using Oficina.Application.UseCases.OrdensServico.Dtos;

namespace Oficina.Application.UseCases.OrdensServico.Interfaces;

public interface IAdicionarInsumoNaOrdemServicoUseCase
{
    /// <summary>Inclui um insumo na OS com a quantidade informada, reservando o estoque.</summary>
    /// <returns>O item incluído, ou <c>null</c> se a OS não existir.</returns>
    Task<OrdemServicoInsumoOutput?> ExecutarAsync(int idOs, int idInsumo, int quantidade, CancellationToken cancellationToken = default);
}
