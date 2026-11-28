using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Clientes;

public interface IObterClientePorIdUseCase
{
    /// <returns>O cliente, ou <c>null</c> se ele não existir.</returns>
    Task<ClienteOutput?> ExecutarAsync(int idCliente, CancellationToken cancellationToken = default);
}

public sealed class ObterClientePorIdUseCase(IClienteRepository clienteRepository) : IObterClientePorIdUseCase
{
    public async Task<ClienteOutput?> ExecutarAsync(int idCliente, CancellationToken cancellationToken = default) =>
        await clienteRepository.ObterPorIdAsync(idCliente, cancellationToken) is { } cliente
            ? ClienteOutput.De(cliente)
            : null;
}
