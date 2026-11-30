namespace Oficina.Application.UseCases.Clientes.Dtos;

public sealed record AtualizarClienteInput(int IdCliente, string Nome, string Email, string Telefone);
