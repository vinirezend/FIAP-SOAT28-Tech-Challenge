using Oficina.Application.UseCases.Veiculos.Dtos;

namespace Oficina.Application.UseCases.Veiculos.Interfaces;

public interface IObterVeiculoPorPlacaUseCase
{
    /// <returns>O veículo correspondente à placa, ou <c>null</c> se não encontrado.</returns>
    Task<VeiculoOutput?> ExecutarAsync(string placa, CancellationToken cancellationToken = default);
}
