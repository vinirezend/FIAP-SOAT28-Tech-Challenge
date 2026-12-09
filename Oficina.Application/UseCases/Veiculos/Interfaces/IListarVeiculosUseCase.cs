using Oficina.Application.UseCases.Veiculos.Dtos;

namespace Oficina.Application.UseCases.Veiculos.Interfaces;

public interface IListarVeiculosUseCase
{
    /// <returns>Uma lista de todos os veículos.</returns>
    Task<IReadOnlyList<VeiculoOutput>> ExecutarAsync(CancellationToken cancellationToken = default);
}
