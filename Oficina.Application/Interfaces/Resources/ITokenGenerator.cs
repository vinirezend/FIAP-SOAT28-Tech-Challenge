using System.Security.Claims;

namespace Oficina.Application.Interfaces.Resources
{
    /// <summary>
    /// Porta para assinar o JWT de acesso. A regra de quem pode logar e quais claims recebe
    /// é do <see cref="UseCases.Autenticacao.AutenticarUsuarioUseCase"/>; aqui só se assina o token.
    /// </summary>
    public interface ITokenGenerator
    {
        string GerarTokenAcesso(IEnumerable<Claim> claims);
    }
}
