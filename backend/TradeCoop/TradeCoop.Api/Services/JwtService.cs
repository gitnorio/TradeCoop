using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TradeCoop.Api.Models;

namespace TradeCoop.Api.Services;

public class JwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        // 1. Créer les "claims" (informations de l'utilisateur)
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // ID unique du token
        };

        // 2. Récupérer la clé secrète
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)
        );

        // 3. Créer les credentials de signature
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // 4. Définir la date d'expiration
        var expirationDays = int.Parse(_configuration["Jwt:ExpirationInDays"]!);
        var expiration = DateTime.UtcNow.AddDays(expirationDays);

        // 5. Créer le token
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiration,
            signingCredentials: credentials
        );

        // 6. Retourner le token en string
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}