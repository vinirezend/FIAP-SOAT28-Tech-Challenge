using Oficina.Application.UseCases.Veiculos.Dtos;

namespace Oficina.Application.UseCases.Veiculos.Interfaces;

public interface IObterVeiculoPorIdUseCase
{
    /// <returns>O veículo correspondente ao ID, ou <c>null</c> se não encontrado.</returns>
    Task<VeiculoOutput?> ExecutarAsync(int idVeiculo, CancellationToken cancellationToken = default);
}
