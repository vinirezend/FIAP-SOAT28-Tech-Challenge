using Oficina.Domain.Entities;

namespace Oficina.Application.UseCases.Colaboradores.Dtos;

public sealed record ColaboradorOutput(
    int IdColaborador,
    string Nome,
    string Cpf,
    string Email,
    bool Ativo,
    int IdDepartamento,
    int? IdUsuario)
{
    public static ColaboradorOutput De(Colaborador colaborador) => new(
        colaborador.IdColaborador,
        colaborador.Nome,
        colaborador.Cpf.Numero,
        colaborador.Email.Endereco,
        colaborador.Ativo,
        (int)colaborador.IdDepartamento,
        colaborador.IdUsuario);
}
