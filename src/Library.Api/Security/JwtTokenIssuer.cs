using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Library.Application.Users;
using Microsoft.IdentityModel.Tokens;

namespace Library.Api.Security;

public sealed class JwtTokenIssuer(SymmetricSecurityKey key, TimeProvider clock)
    : ITokenIssuer
{
    public const string Issuer = "LibraryManagement";
    public const string Audience = "LibraryManagement.Api";

    public TokenResponse Issue(int userId)
    {
        const int expiresIn = 1800;
        var now = clock.GetUtcNow().UtcDateTime;

        var token = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub,
                    userId.ToString(CultureInfo.InvariantCulture))
            ],
            notBefore: now,
            expires: now.AddSeconds(expiresIn),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new TokenResponse(
            new JwtSecurityTokenHandler().WriteToken(token), "Bearer", expiresIn);
    }
}