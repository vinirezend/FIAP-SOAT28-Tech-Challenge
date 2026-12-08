namespace Oficina.Application.UseCases.Veiculo.Interfaces;

public interface IObterVeiculoPorIdUseCase
{
    /// <returns>O veículo correspondente ao ID, ou null se não encontrado.</returns>
    Task<VeiculoOutput?> ExecutarAsync(int idVeiculo, CancellationToken cancellationToken = default);
}
