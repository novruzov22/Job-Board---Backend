using Kursello.Domain.Interfaces;
using Kursello.Common.Helpers;
using Kursello.Common.Models;
using Microsoft.Extensions.Options;

namespace Kursello.Infrastructure.Services
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _jwtSettings;

        public JwtService(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }

        public string GenerateToken(int userId, string email)
        {
            return JwtHelper.GenerateJwtToken(userId, email, _jwtSettings.Secret, _jwtSettings.TokenExpirationMinutes);
        }

        public (int userId, string email)? ValidateToken(string token)
        {
            var principal = JwtHelper.ValidateToken(token, _jwtSettings.Secret);
            if (principal == null) return null;

            var userIdClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var emailClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

            if (int.TryParse(userIdClaim, out var userId) && !string.IsNullOrEmpty(emailClaim))
            {
                return (userId, emailClaim);
            }

            return null;
        }

        public string GenerateRefreshToken()
        {
            return Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
        }
    }
}