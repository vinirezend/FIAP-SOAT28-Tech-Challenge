using Oficina.Application.UseCases.Usuarios.Dtos;

namespace Oficina.Application.UseCases.Usuarios.Interfaces;

public interface IObterUsuarioPorIdUseCase
{
    /// <returns>O usuário, ou <c>null</c> se ele não existir.</returns>
    Task<UsuarioOutput?> ExecutarAsync(int idUsuario, CancellationToken cancellationToken = default);
}
