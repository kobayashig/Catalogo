using System.Text;
using Catalogo.Infraestructure.Settings;
using Microsoft.IdentityModel.Tokens;

namespace Catalogo.Infraestructure.Security;

public static class TokenHelpers
{
    public static TokenValidationParameters GetTokenValidationParameters(JwtSettings settings)
    {
        var tokenKey = Encoding.UTF8.GetBytes(settings.SecretKey);

        return new TokenValidationParameters
        {
            ValidateLifetime = true,
            //ClockSkew = TimeSpan.Zero,
            ValidateAudience = false,
            //ValidAudience = settings.Audience,
            ValidateIssuer = false,
            //ValidIssuer = settings.Issuer,
            ValidateIssuerSigningKey = false,
            IssuerSigningKey = new SymmetricSecurityKey(tokenKey)
        };
    }
}