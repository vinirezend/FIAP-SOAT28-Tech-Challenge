using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Clientes;

public interface IObterClientePorDocumentoUseCase
{
    /// <returns>O cliente, ou <c>null</c> se nenhum cliente tiver o documento informado.</returns>
    Task<ClienteOutput?> ExecutarAsync(string documento, CancellationToken cancellationToken = default);
}

public sealed class ObterClientePorDocumentoUseCase(IClienteRepository clienteRepository) : IObterClientePorDocumentoUseCase
{
    public async Task<ClienteOutput?> ExecutarAsync(string documento, CancellationToken cancellationToken = default) =>
        await clienteRepository.ObterPorDocumentoAsync(documento, cancellationToken) is { } cliente
            ? ClienteOutput.De(cliente)
            : null;
}
