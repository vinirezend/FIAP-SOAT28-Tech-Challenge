using Oficina.Application.UseCases.Insumos.Dtos;
using Oficina.Application.UseCases.Insumos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Insumos;

/// <summary>
/// Pesquisa insumos cujo nome ou descrição contenham o termo informado.
/// </summary>
public sealed class PesquisarInsumosUseCase(IInsumoRepository insumoRepository) : IPesquisarInsumosUseCase
{
    public async Task<IReadOnlyList<InsumoOutput>> ExecutarAsync(string termo, CancellationToken cancellationToken = default)
    {
        var insumos = await insumoRepository.PesquisarAsync(termo, cancellationToken);
        if (insumos == null || !insumos.Any())
            return Array.Empty<InsumoOutput>();

        return insumos.Select(InsumoOutput.De).ToList();
    }

}
