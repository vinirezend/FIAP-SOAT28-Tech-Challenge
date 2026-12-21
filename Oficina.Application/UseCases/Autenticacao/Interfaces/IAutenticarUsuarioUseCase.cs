using Oficina.Application.UseCases.Autenticacao.Dtos;

namespace Oficina.Application.UseCases.Autenticacao.Interfaces;

public interface IAutenticarUsuarioUseCase
{
    /// <returns>O token JWT, ou <c>null</c> se login, senha ou colaborador vinculado não passarem na validação.</returns>
    Task<string?> ExecutarAsync(AutenticarUsuarioInput input, CancellationToken cancellationToken = default);
}
