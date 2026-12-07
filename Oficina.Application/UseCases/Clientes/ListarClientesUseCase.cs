using Oficina.Application.UseCases.Clientes.Dtos;
using Oficina.Application.UseCases.Clientes.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Clientes;

public sealed class ListarClientesUseCase(IClienteRepository clienteRepository) : IListarClientesUseCase
{
    public async Task<IReadOnlyList<ClienteOutput>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var clientes = await clienteRepository.ObterTodosAsync(cancellationToken);
        return clientes.Select(ClienteOutput.De).ToList();
    }
}
