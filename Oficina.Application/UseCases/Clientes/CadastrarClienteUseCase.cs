using Oficina.Application.UseCases.Clientes.Dtos;
using Oficina.Application.UseCases.Clientes.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces.Repositories;
using Oficina.Domain.ValueObjects;

namespace Oficina.Application.UseCases.Clientes;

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
