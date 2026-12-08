namespace Oficina.Application.UseCases.Veiculo.Interfaces;
public interface ICadastrarVeiculoUseCase
{
    Task<VeiculoOutput> ExecutarAsync(CadastrarVeiculoInput input, CancellationToken cancellationToken = default);
}