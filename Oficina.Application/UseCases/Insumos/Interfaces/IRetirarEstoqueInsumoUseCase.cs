using Oficina.Application.UseCases.Insumos.Dtos;

namespace Oficina.Application.UseCases.Insumos.Interfaces;

public interface IRetirarEstoqueInsumoUseCase
{
    /// <returns>O insumo após a baixa em estoque.</returns>
    Task<InsumoOutput> ExecutarAsync(int idInsumo, int quantidade, CancellationToken cancellationToken = default);
}
