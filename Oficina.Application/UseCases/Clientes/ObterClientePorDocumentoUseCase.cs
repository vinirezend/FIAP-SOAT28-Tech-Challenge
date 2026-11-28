using Oficina.Application.UseCases.Clientes.Dtos;
using Oficina.Application.UseCases.Clientes.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Clientes;

public sealed class ObterClientePorDocumentoUseCase(IClienteRepository clienteRepository) : IObterClientePorDocumentoUseCase
{
    public async Task<ClienteOutput?> ExecutarAsync(string documento, CancellationToken cancellationToken = default) =>
        await clienteRepository.ObterPorDocumentoAsync(documento, cancellationToken) is { } cliente
            ? ClienteOutput.De(cliente)
            : null;
}
