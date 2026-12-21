using Microsoft.IdentityModel.Tokens;
using Oficina.Application.Interfaces.Resources;
using Oficina.Infrastructure.Configurations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Oficina.Infrastructure.Resources
{
    public class TokenGenerator(TokenConfiguration configuration) : ITokenGenerator
    {
        public string GerarTokenAcesso(IEnumerable<Claim> claims)
        {
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.Secret));
            var signCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var options = new JwtSecurityToken(
                    issuer: configuration.Issuer,
                    audience: configuration.Audience,
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(configuration.Minutes),
                    signingCredentials: signCredentials);

            return new JwtSecurityTokenHandler().WriteToken(options);
        }
    }
}
