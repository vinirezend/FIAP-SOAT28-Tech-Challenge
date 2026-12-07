using Oficina.Application.UseCases.Clientes.Dtos;

namespace Oficina.Application.UseCases.Clientes.Interfaces;

public interface IObterClientePorIdUseCase
{
    /// <returns>O cliente, ou <c>null</c> se ele não existir.</returns>
    Task<ClienteOutput?> ExecutarAsync(int idCliente, CancellationToken cancellationToken = default);
}
