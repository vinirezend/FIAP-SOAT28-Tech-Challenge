using Microsoft.IdentityModel.Tokens;
using Oficina.Infrastructure.Configurations;
using Oficina.Infrastructure.Resources;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Oficina.Tests.Infraestructure.Resources;

/// <summary>
/// Assina o JWT a partir das claims recebidas. Quem decide login/senha/claims é o
/// <see cref="Application.UseCases.Autenticacao.AutenticarUsuarioUseCase"/>, testado à parte.
/// </summary>
public class TokenGeneratorTests
{
    private readonly TokenConfiguration _configuration;
    private readonly TokenGenerator _tokenGenerator;

    public TokenGeneratorTests()
    {
        _configuration = new TokenConfiguration
        {
            Secret = "chave-de-teste-com-tamanho-suficiente-123456",
            Issuer = "Oficina.Tests",
            Audience = "Oficina.Tests.Client",
            Minutes = 60
        };

        _tokenGenerator = new TokenGenerator(_configuration);
    }

    private static List<Claim> CriarClaims() =>
    [
        new(ClaimTypes.NameIdentifier, "1"),
        new(JwtRegisteredClaimNames.UniqueName, "usuario@teste.com")
    ];

    [Fact]
    public void GerarTokenAcesso_DeveIncluirIssuerAudienceEClaimsInformadas()
    {
        var token = _tokenGenerator.GerarTokenAcesso(CriarClaims());

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal(_configuration.Issuer, jwt.Issuer);
        Assert.Contains(_configuration.Audience, jwt.Audiences);
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.NameIdentifier && c.Value == "1");
        Assert.Contains(jwt.Claims, c => c.Type == JwtRegisteredClaimNames.UniqueName && c.Value == "usuario@teste.com");
    }

    [Fact]
    public void GerarTokenAcesso_DeveGerarTokenComAssinaturaValidaEExpiracaoCorreta()
    {
        var token = _tokenGenerator.GerarTokenAcesso(CriarClaims());

        var handler = new JwtSecurityTokenHandler();
        var parametrosValidacao = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _configuration.Issuer,

            ValidateAudience = true,
            ValidAudience = _configuration.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.Secret)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        var principal = handler.ValidateToken(token, parametrosValidacao, out var tokenValidado);

        Assert.True(principal.Identity?.IsAuthenticated);
        var jwt = Assert.IsType<JwtSecurityToken>(tokenValidado);

        var agora = DateTime.UtcNow;
        Assert.True(jwt.ValidTo > agora);
        Assert.True(jwt.ValidTo <= agora.AddMinutes(_configuration.Minutes).AddSeconds(5));
    }
}
