using Oficina.Api.DTO.Colaborador;
using Oficina.Application.UseCases.Colaboradores.Dtos;

namespace Oficina.Api.Presenters;

public static class ColaboradorPresenter
{
    public static ColaboradorResponse ParaResponse(ColaboradorOutput output) => new()
    {
        IdColaborador = output.IdColaborador,
        Nome = output.Nome,
        Cpf = output.Cpf,
        Email = output.Email,
        Ativo = output.Ativo,
        IdDepartamento = output.IdDepartamento,
        IdUsuario = output.IdUsuario
    };
}
