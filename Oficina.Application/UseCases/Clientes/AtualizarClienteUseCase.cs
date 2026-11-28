using Oficina.Domain.Interfaces.Repositories;
using Oficina.Domain.ValueObjects;

namespace Oficina.Application.UseCases.Clientes;

public sealed record AtualizarClienteInput(int IdCliente, string Nome, string Email, string Telefone);

public interface IAtualizarClienteUseCase
{
    /// <returns>O cliente atualizado, ou <c>null</c> se ele não existir.</returns>
    Task<ClienteOutput?> ExecutarAsync(AtualizarClienteInput input, CancellationToken cancellationToken = default);
}

/// <summary>
/// Atualiza nome, e-mail e telefone de um cliente. O documento não pode ser alterado.
/// </summary>
public sealed class AtualizarClienteUseCase(IClienteRepository clienteRepository) : IAtualizarClienteUseCase
{
    public async Task<ClienteOutput?> ExecutarAsync(AtualizarClienteInput input, CancellationToken cancellationToken = default)
    {
        var cliente = await clienteRepository.ObterPorIdAsync(input.IdCliente, cancellationToken);
        if (cliente is null)
            return null;

        cliente.Atualizar(
            input.Nome,
            Email.Criar(input.Email),
            Telefone.Criar(input.Telefone));

        await clienteRepository.AtualizarAsync(cliente, cancellationToken);
        return ClienteOutput.De(cliente);
    }
}
