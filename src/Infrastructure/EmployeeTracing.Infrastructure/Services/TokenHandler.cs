using System.IdentityModel.Tokens.Jwt;
using System.Text;
using EmployeeTracing.Application.RequestDtos.Token;
using EmployeeTracing.Application.ServiceAbstractions.Token;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace EmployeeTracing.Infrastructure.Services;

public class TokenHandler : ITokenHandler
{
 
    private readonly IConfiguration _configuration;

    public TokenHandler(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public TokenDto CreateAccessToken(int minutes)
    {
        TokenDto token = new();
        SymmetricSecurityKey securityKey = new (Encoding.UTF8.GetBytes(_configuration["Jwt:SecurityKey"]));
        SigningCredentials signingCredentials = new (securityKey, SecurityAlgorithms.HmacSha256);
        token.Expiration = DateTime.UtcNow.AddMinutes(minutes);
        JwtSecurityToken securityToken = new(
            audience: _configuration["Jwt:Audience"],
            issuer: _configuration["Jwt:Issuer"],
            signingCredentials: signingCredentials,
            expires: token.Expiration,
            notBefore: DateTime.UtcNow
        );
        JwtSecurityTokenHandler tokenHandler = new();
        token.AccessToken = tokenHandler.WriteToken(securityToken);
        return token;
    }

    public TokenDto CreateRefreshToken(int minutes)
    {
        throw new NotImplementedException();
    }
}