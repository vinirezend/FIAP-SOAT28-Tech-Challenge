using Oficina.Application.UseCases.Insumos.Dtos;

namespace Oficina.Application.UseCases.Insumos.Interfaces;

public interface IAdicionarEstoqueInsumoUseCase
{
    /// <returns>O insumo após a entrada em estoque.</returns>
    Task<InsumoOutput> ExecutarAsync(int idInsumo, int quantidade, CancellationToken cancellationToken = default);
}
