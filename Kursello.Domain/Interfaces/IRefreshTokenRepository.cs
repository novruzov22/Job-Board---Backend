using Kursello.Domain.Entities;

namespace Kursello.Domain.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task<RefreshToken?> GetByUserIdAsync(int userId);
        Task AddAsync(RefreshToken token);
        Task UpdateAsync(RefreshToken token);
        Task RevokeDescendantsAsync(RefreshToken token, string ipAddress);
        Task RevokeAllForUserAsync(int userId, string ipAddress);
    }
}