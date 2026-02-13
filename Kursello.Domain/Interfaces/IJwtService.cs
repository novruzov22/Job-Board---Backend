namespace Kursello.Domain.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(int userId, string email);
        (int userId, string email)? ValidateToken(string token);
        string GenerateRefreshToken();
    }
}