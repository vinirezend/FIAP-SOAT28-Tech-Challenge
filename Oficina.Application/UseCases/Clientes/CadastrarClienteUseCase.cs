using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using Oficina.Domain.ValueObjects;

namespace Oficina.Application.UseCases.Clientes;

/// <param name="Documento">CPF ou CNPJ, com ou sem máscara; o tipo é identificado pelo próprio documento.</param>
public sealed record CadastrarClienteInput(string Nome, string Documento, string Email, string Telefone);

public interface ICadastrarClienteUseCase
{
    Task<ClienteOutput> ExecutarAsync(CadastrarClienteInput input, CancellationToken cancellationToken = default);
}

/// <summary>
/// Cadastra um novo cliente. As validações de documento, e-mail e telefone ficam nos value objects.
/// </summary>
public sealed class CadastrarClienteUseCase(IClienteRepository clienteRepository) : ICadastrarClienteUseCase
{
    public async Task<ClienteOutput> ExecutarAsync(CadastrarClienteInput input, CancellationToken cancellationToken = default)
    {
        var cliente = Cliente.Criar(
            input.Nome,
            Documento.Criar(input.Documento),
            Email.Criar(input.Email),
            Telefone.Criar(input.Telefone));

        cliente = await clienteRepository.AdicionarAsync(cliente, cancellationToken);
        return ClienteOutput.De(cliente);
    }
}
