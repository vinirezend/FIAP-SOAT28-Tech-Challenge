using Oficina.Application.UseCases.Veiculos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Veiculos;

/// <summary>
/// Remove um veículo. A verificação de existência fica aqui, e não mais no controller.
/// </summary>
public sealed class RemoverVeiculoUseCase(IVeiculoRepository veiculoRepository) : IRemoverVeiculoUseCase
{
    public async Task<bool> ExecutarAsync(int idVeiculo, CancellationToken cancellationToken = default)
    {
        if (await veiculoRepository.ObterPorIdAsync(idVeiculo, cancellationToken) is null)
            return false;

        await veiculoRepository.RemoverAsync(idVeiculo, cancellationToken);
        return true;
    }
}
