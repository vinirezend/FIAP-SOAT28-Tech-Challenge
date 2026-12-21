using Oficina.Domain.Interfaces.Repositories;
using Oficina.Application.UseCases.Usuarios.Interfaces;
using Oficina.Application.UseCases.Usuarios.Dtos;

namespace Oficina.Application.UseCases.Usuarios;

public sealed class ObterUsuarioPorIdUseCase(IUsuarioRepository usuarioRepository) : IObterUsuarioPorIdUseCase
{
    public async Task<UsuarioOutput?> ExecutarAsync(int idUsuario, CancellationToken cancellationToken = default) =>
        await usuarioRepository.ObterAsync(idUsuario, cancellationToken) is { } usuario
            ? UsuarioOutput.De(usuario)
            : null;
}