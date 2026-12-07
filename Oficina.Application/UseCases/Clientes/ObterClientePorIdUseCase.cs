using Oficina.Application.UseCases.Clientes.Dtos;
using Oficina.Application.UseCases.Clientes.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Clientes;

public sealed class ObterClientePorIdUseCase(IClienteRepository clienteRepository) : IObterClientePorIdUseCase
{
    public async Task<ClienteOutput?> ExecutarAsync(int idCliente, CancellationToken cancellationToken = default) =>
        await clienteRepository.ObterPorIdAsync(idCliente, cancellationToken) is { } cliente
            ? ClienteOutput.De(cliente)
            : null;
}
