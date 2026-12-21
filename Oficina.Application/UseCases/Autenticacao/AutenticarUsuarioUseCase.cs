using System.Security.Claims;
using Oficina.Application.Interfaces.Resources;
using Oficina.Application.UseCases.Autenticacao.Dtos;
using Oficina.Application.UseCases.Autenticacao.Interfaces;
using Oficina.Domain.Interfaces.Repositories;

namespace Oficina.Application.UseCases.Autenticacao;

public sealed class AutenticarUsuarioUseCase(
    IUsuarioRepository usuarioRepository,
    IPasswordHasher passwordHasher,
    ITokenGenerator tokenGenerator) : IAutenticarUsuarioUseCase
{
    // Nomes de claims registrados pelo JWT (JwtRegisteredClaimNames.UniqueName / .Jti) — evita trazer
    // o pacote System.IdentityModel.Tokens.Jwt pra Application só por essas duas constantes.
    private const string ClaimUniqueName = "unique_name";
    private const string ClaimJti = "jti";

    public async Task<string?> ExecutarAsync(AutenticarUsuarioInput input, CancellationToken cancellationToken = default)
    {
        var usuario = await usuarioRepository.ObterPorLoginAsync(input.Login, cancellationToken);

        if (usuario is null || !usuario.UsuarioAtivo || !passwordHasher.Verificar(input.Senha, usuario.Senha))
            return null;

        if (usuario.IdColaborador.HasValue && usuario.ColaboradorAtivo != true)
            return null;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new(ClaimUniqueName, usuario.Login),
            new(ClaimJti, Guid.NewGuid().ToString("N"))
        };

        if (usuario.IdColaborador.HasValue)
        {
            claims.Add(new Claim("id_colaborador", usuario.IdColaborador.Value.ToString()));

            if (!string.IsNullOrWhiteSpace(usuario.Cpf))
                claims.Add(new Claim("cpf", usuario.Cpf));

            if (!string.IsNullOrWhiteSpace(usuario.Email))
                claims.Add(new Claim(ClaimTypes.Email, usuario.Email));

            if (usuario.IdDepartamento.HasValue)
                claims.Add(new Claim("id_departamento", usuario.IdDepartamento.Value.ToString()));
        }

        return tokenGenerator.GerarTokenAcesso(claims);
    }
}
