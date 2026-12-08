namespace Oficina.Application.UseCases.Veiculo.Interfaces;
public interface IListarVeiculosUseCase
{
    /// <returns>Uma lista de todos os veículos.</returns>
    Task<IEnumerable<VeiculoOutput>> ExecutarAsync(CancellationToken cancellationToken = default);
}