using Oficina.Domain.Entities;

namespace Oficina.Application.UseCases.Usuarios.Dtos;

/// <summary>
/// Dados públicos do usuário. A senha nunca atravessa essa fronteira.
/// </summary>
public sealed record UsuarioOutput(int IdUsuario, string Login, bool Ativo)
{
    public static UsuarioOutput De(Usuario usuario) => new(
        usuario.IdUsuario,
        usuario.Login,
        usuario.Ativo);
}
