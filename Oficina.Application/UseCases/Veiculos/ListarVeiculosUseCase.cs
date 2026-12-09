using Oficina.Application.UseCases.Veiculos.Dtos;
using Oficina.Application.UseCases.Veiculos.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Veiculos;

/// <summary>
/// Lista todos os veículos cadastrados.
/// </summary>
public sealed class ListarVeiculosUseCase(IVeiculoRepository veiculoRepository) : IListarVeiculosUseCase
{
    public async Task<IReadOnlyList<VeiculoOutput>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var veiculos = await veiculoRepository.ObterTodosAsync(cancellationToken);
        return veiculos.Select(VeiculoOutput.De).ToList();
    }
}
