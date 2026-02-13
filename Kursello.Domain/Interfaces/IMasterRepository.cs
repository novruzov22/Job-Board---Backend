using Kursello.Domain.Entities;

namespace Kursello.Domain.Interfaces
{
    public interface IMasterRepository
    {
        Task<Master?> GetByIdAsync(int id);
        Task<Master?> GetByEmailAsync(string email);
        Task<IEnumerable<Master>> GetAllAsync();
        Task<IEnumerable<Master>> SearchAsync(string? specialization, string? name, decimal? minRating, int? minExperience);
        Task AddAsync(Master master);
        Task UpdateAsync(Master master);
    }
}