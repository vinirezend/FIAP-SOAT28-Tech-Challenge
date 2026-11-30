namespace Oficina.Application.UseCases.Clientes.Interfaces;

public interface IRemoverClienteUseCase
{
    /// <returns><c>true</c> se o cliente foi removido; <c>false</c> se ele não existir.</returns>
    Task<bool> ExecutarAsync(int idCliente, CancellationToken cancellationToken = default);
}
