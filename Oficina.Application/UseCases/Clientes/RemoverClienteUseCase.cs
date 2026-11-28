using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Clientes;

public interface IRemoverClienteUseCase
{
    /// <returns><c>true</c> se o cliente foi removido; <c>false</c> se ele não existir.</returns>
    Task<bool> ExecutarAsync(int idCliente, CancellationToken cancellationToken = default);
}

/// <summary>
/// Remove um cliente. A verificação de existência fica aqui, e não mais no controller.
/// </summary>
public sealed class RemoverClienteUseCase(IClienteRepository clienteRepository) : IRemoverClienteUseCase
{
    public async Task<bool> ExecutarAsync(int idCliente, CancellationToken cancellationToken = default)
    {
        if (await clienteRepository.ObterPorIdAsync(idCliente, cancellationToken) is null)
            return false;

        await clienteRepository.RemoverAsync(idCliente, cancellationToken);
        return true;
    }
}
