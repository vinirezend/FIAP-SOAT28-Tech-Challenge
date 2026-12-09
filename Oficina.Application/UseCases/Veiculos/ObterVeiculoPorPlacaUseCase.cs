using Oficina.Application.UseCases.Veiculos.Dtos;
using Oficina.Application.UseCases.Veiculos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Veiculos;

/// <summary>
/// Obtém um veículo pela sua placa. Retorna null se o veículo não for encontrado.
/// </summary>
public sealed class ObterVeiculoPorPlacaUseCase(IVeiculoRepository veiculoRepository) : IObterVeiculoPorPlacaUseCase
{
    public async Task<VeiculoOutput?> ExecutarAsync(string placa, CancellationToken cancellationToken = default) =>
        await veiculoRepository.ObterPorPlacaAsync(placa, cancellationToken) is { } veiculo
            ? VeiculoOutput.De(veiculo)
            : null;
}
