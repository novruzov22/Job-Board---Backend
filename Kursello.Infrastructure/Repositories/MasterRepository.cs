using Microsoft.EntityFrameworkCore;
using Kursello.Domain.Entities;
using Kursello.Domain.Interfaces;
using Kursello.Infrastructure.Data;

namespace Kursello.Infrastructure.Repositories
{
    public class MasterRepository : IMasterRepository
    {
        private readonly ApplicationDbContext _context;

        public MasterRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Master?> GetByIdAsync(int id)
        {
            return await _context.Masters
                .Include(m => m.Portfolio)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Master?> GetByEmailAsync(string email)
        {
            return await _context.Masters
                .Include(m => m.Portfolio)
                .FirstOrDefaultAsync(m => m.Email == email);
        }

        public async Task<IEnumerable<Master>> GetAllAsync()
        {
            return await _context.Masters
                .Include(m => m.Portfolio)
                .ToListAsync();
        }

        public async Task<IEnumerable<Master>> SearchAsync(string? specialization, string? name, decimal? minRating, int? minExperience)
        {
            var query = _context.Masters
                .Include(m => m.Portfolio)
                .AsQueryable();

            if (!string.IsNullOrEmpty(specialization))
                query = query.Where(m => m.Specialization != null && m.Specialization.Contains(specialization));

            if (!string.IsNullOrEmpty(name))
                query = query.Where(m => 
                    m.FirstName.Contains(name) || 
                    m.LastName.Contains(name) ||
                    (m.FirstName + " " + m.LastName).Contains(name));

            if (minRating.HasValue)
                query = query.Where(m => m.Rating >= minRating.Value);

            if (minExperience.HasValue)
                query = query.Where(m => m.ExperienceYears >= minExperience.Value);

            return await query.ToListAsync();
        }

        public async Task AddAsync(Master master)
        {
            await _context.Masters.AddAsync(master);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Master master)
        {
            master.UpdatedAt = DateTime.UtcNow;
            _context.Masters.Update(master);
            await _context.SaveChangesAsync();
        }
    }
}