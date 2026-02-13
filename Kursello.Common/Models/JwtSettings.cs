namespace Kursello.Common.Models
{
    public class JwtSettings
    {
        public string Secret { get; set; } = string.Empty;
        public int TokenExpirationMinutes { get; set; } = 60;
        public int RefreshTokenExpirationDays { get; set; } = 7;
        public string? Issuer { get; set; }
        public string? Audience { get; set; }
    }
}