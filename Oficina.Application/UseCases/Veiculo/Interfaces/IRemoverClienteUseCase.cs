namespace Oficina.Application.UseCases.Veiculo.Interfaces;
public interface IRemoverClienteUseCase
{
    /// <returns>Uma tarefa que representa a operação de remoção do cliente.</returns>
    Task ExecutarAsync(int idCliente, CancellationToken cancellationToken = default);
}