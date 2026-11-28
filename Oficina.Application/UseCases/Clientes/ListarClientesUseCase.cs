using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Clientes;

public interface IListarClientesUseCase
{
    Task<IReadOnlyList<ClienteOutput>> ExecutarAsync(CancellationToken cancellationToken = default);
}

public sealed class ListarClientesUseCase(IClienteRepository clienteRepository) : IListarClientesUseCase
{
    public async Task<IReadOnlyList<ClienteOutput>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var clientes = await clienteRepository.ObterTodosAsync(cancellationToken);
        return clientes.Select(ClienteOutput.De).ToList();
    }
}
