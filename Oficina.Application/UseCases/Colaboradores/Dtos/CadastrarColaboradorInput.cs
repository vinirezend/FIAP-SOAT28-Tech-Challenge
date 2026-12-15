namespace Oficina.Application.UseCases.Colaboradores.Dtos;

public sealed record CadastrarColaboradorInput(
    string Nome,
    string Cpf,
    string Email,
    int IdDepartamento,
    int? IdUsuario);
