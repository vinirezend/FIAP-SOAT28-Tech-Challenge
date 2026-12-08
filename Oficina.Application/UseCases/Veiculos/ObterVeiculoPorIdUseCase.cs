using Oficina.Application.UseCases.Veiculos.Dtos;
using Oficina.Application.UseCases.Veiculos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Veiculos;

/// <summary>
/// Obtém um veículo pelo seu ID. Retorna null se o veículo não for encontrado.
/// </summary>
public sealed class ObterVeiculoPorIdUseCase(IVeiculoRepository veiculoRepository) : IObterVeiculoPorIdUseCase
{
    public async Task<VeiculoOutput?> ExecutarAsync(int idVeiculo, CancellationToken cancellationToken = default) =>
        await veiculoRepository.ObterPorIdAsync(idVeiculo, cancellationToken) is { } veiculo
            ? VeiculoOutput.De(veiculo)
            : null;
}
