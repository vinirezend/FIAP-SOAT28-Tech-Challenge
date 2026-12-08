namespace Oficina.Application.UseCases.Veiculo.Interfaces;

public interface IAtualizarVeiculoUseCase
{
    Task<VeiculoOutput> ExecutarAsync(AtualizarVeiculoInput input, CancellationToken cancellationToken = default);
}