namespace Oficina.Application.UseCases.Veiculo.Interfaces;

public interface IObterVeiculoPorPlacaUseCase
{
    /// <returns>O veículo correspondente à placa, ou null se não encontrado.</returns>
    Task<VeiculoOutput?> ExecutarAsync(string placa, CancellationToken cancellationToken = default);
}