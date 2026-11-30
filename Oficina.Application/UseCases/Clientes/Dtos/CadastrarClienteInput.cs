namespace Oficina.Application.UseCases.Clientes.Dtos;

/// <param name="Documento">CPF ou CNPJ, com ou sem máscara; o tipo é identificado pelo próprio documento.</param>
public sealed record CadastrarClienteInput(string Nome, string Documento, string Email, string Telefone);
