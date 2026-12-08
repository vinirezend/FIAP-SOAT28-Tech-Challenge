namespace Oficina.Application.UseCases.Veiculos.Interfaces;

public interface IRemoverVeiculoUseCase
{
    /// <returns><c>true</c> se o veículo foi removido; <c>false</c> se ele não existir.</returns>
    Task<bool> ExecutarAsync(int idVeiculo, CancellationToken cancellationToken = default);
}
