using Microsoft.EntityFrameworkCore;
using Kursello.Domain.Entities;
using Kursello.Domain.Interfaces;
using Kursello.Infrastructure.Data;

namespace Kursello.Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly ApplicationDbContext _context;

        public RefreshTokenRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            return await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == token);
        }

        public async Task<RefreshToken?> GetByUserIdAsync(int userId)
        {
            return await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.UserId == userId && rt.Expires > DateTime.UtcNow);
        }

        public async Task AddAsync(RefreshToken token)
        {
            await _context.RefreshTokens.AddAsync(token);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(RefreshToken token)
        {
            _context.RefreshTokens.Update(token);
            await _context.SaveChangesAsync();
        }

        public async Task RevokeDescendantsAsync(RefreshToken token, string ipAddress)
        {
            if (!string.IsNullOrEmpty(token.ReplacedByToken))
            {
                var childToken = await GetByTokenAsync(token.ReplacedByToken);
                if (childToken != null && childToken.Expires > DateTime.UtcNow)
                {
                    childToken.Revoked = DateTime.UtcNow;
                    childToken.RevokedByIp = ipAddress;
                    await UpdateAsync(childToken);
                    await RevokeDescendantsAsync(childToken, ipAddress);
                }
            }
        }

        public async Task RevokeAllForUserAsync(int userId, string ipAddress)
        {
            var tokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == userId && rt.Expires > DateTime.UtcNow)
                .ToListAsync();

            foreach (var token in tokens)
            {
                token.Revoked = DateTime.UtcNow;
                token.RevokedByIp = ipAddress;
            }

            await _context.SaveChangesAsync();
        }
    }
}