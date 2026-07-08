using FinanceTracker.API.Configuration;
using FinanceTracker.Application.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace FinanceTracker.API.Services
{
    public class TokenService : ITokenService
    {
        private readonly JWTSettings _jwtSettings;
        public TokenService(IOptions<JWTSettings> jWTSettings) 
        {
            _jwtSettings = jWTSettings.Value;
        }
        public string GenerateToken(Guid userId, string email)
        {
            var Claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email)
            };
            // Secret key — converted to bytes for signing
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer, audience: _jwtSettings.Audience, expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes)
                , signingCredentials: credentials, claims: Claims
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
            
               

            
        }

    }
}
