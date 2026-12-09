using Oficina.Application.UseCases.Veiculos.Dtos;

namespace Oficina.Application.UseCases.Veiculos.Interfaces;

public interface IAtualizarVeiculoUseCase
{
    /// <returns>O veículo atualizado, ou <c>null</c> se ele não existir.</returns>
    Task<VeiculoOutput?> ExecutarAsync(AtualizarVeiculoInput input, CancellationToken cancellationToken = default);
}
