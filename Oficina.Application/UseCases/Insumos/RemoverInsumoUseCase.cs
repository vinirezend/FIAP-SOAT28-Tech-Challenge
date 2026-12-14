using Oficina.Domain.Interfaces.Repositories;
using Oficina.Application.UseCases.Insumos.Interfaces;

namespace Oficina.Application.UseCases.Insumos;

/// <summary>
/// Remove um insumo. A verificação de existência fica aqui, e não mais no controller.
/// </summary>
public sealed class RemoverInsumoUseCase(IInsumoRepository insumoRepository) : IRemoverInsumoUseCase
{
    public async Task<bool> ExecutarAsync(int idInsumo, CancellationToken cancellationToken = default)
    {
        if (await insumoRepository.ObterPorIdAsync(idInsumo, cancellationToken) is null)
            return false;

        await insumoRepository.RemoverAsync(idInsumo, cancellationToken);
        return true;
    }
}
