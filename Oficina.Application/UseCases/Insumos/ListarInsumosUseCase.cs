using Oficina.Application.UseCases.Insumos.Dtos;
using Oficina.Application.UseCases.Insumos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Insumos;

/// <summary>
/// Lista todos os insumos cadastrados.
/// </summary>
public sealed class ListarInsumosUseCase(IInsumoRepository insumoRepository) : IListarInsumosUseCase
{
    public async Task<IReadOnlyList<InsumoOutput>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var insumos = await insumoRepository.ObterTodosAsync(cancellationToken);
        return insumos.Select(InsumoOutput.De).ToList();
    }
}