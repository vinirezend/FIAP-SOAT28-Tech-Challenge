using Oficina.Application.UseCases.Veiculos.Dtos;

namespace Oficina.Application.UseCases.Veiculos.Interfaces;

public interface ICadastrarVeiculoUseCase
{
    Task<VeiculoOutput> ExecutarAsync(CadastrarVeiculoInput input, CancellationToken cancellationToken = default);
}
