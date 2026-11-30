using Oficina.Domain.Entities;

namespace Oficina.Application.UseCases.Clientes.Dtos;

/// <summary>
/// Dados de saída dos casos de uso de cliente. Não expõe a entidade nem os value objects para fora da Application.
/// </summary>
public sealed record ClienteOutput(
    int IdCliente,
    string Nome,
    string Documento,
    string TipoDocumento,
    string Email,
    string Telefone)
{
    public static ClienteOutput De(Cliente cliente) => new(
        cliente.IdCliente,
        cliente.Nome,
        cliente.Documento.Numero,
        cliente.Documento.Tipo.ToString(),
        cliente.Email.Endereco,
        cliente.Telefone.Numero);
}
