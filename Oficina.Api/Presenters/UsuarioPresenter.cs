using Oficina.Api.DTO.Usuario;
using Oficina.Application.UseCases.Usuarios.Dtos;

namespace Oficina.Api.Presenters;

public static class UsuarioPresenter
{
    public static UsuarioResponse ParaResponse(UsuarioOutput usuarioOutput) => new()
    {
        IdUsuario = usuarioOutput.IdUsuario,
        Login = usuarioOutput.Login,
        Ativo = usuarioOutput.Ativo
    };
}
