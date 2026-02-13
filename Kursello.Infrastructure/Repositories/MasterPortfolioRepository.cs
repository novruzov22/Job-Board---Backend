using Microsoft.EntityFrameworkCore;
using Kursello.Domain.Entities;
using Kursello.Domain.Interfaces;
using Kursello.Infrastructure.Data;

namespace Kursello.Infrastructure.Repositories
{
    public class MasterPortfolioRepository : IMasterPortfolioRepository
    {
        private readonly ApplicationDbContext _context;

        public MasterPortfolioRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MasterPortfolio?> GetByIdAsync(int id)
        {
            return await _context.MasterPortfolios
                .Include(p => p.Master)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<MasterPortfolio>> GetByMasterIdAsync(int masterId)
        {
            return await _context.MasterPortfolios
                .Where(p => p.MasterId == masterId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(MasterPortfolio portfolio)
        {
            await _context.MasterPortfolios.AddAsync(portfolio);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(MasterPortfolio portfolio)
        {
            _context.MasterPortfolios.Update(portfolio);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var portfolio = await GetByIdAsync(id);
            if (portfolio != null)
            {
                _context.MasterPortfolios.Remove(portfolio);
                await _context.SaveChangesAsync();
            }
        }
    }
}