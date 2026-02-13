using Kursello.Domain.Entities;

namespace Kursello.Domain.Interfaces
{
    public interface IMasterPortfolioRepository
    {
        Task<MasterPortfolio?> GetByIdAsync(int id);
        Task<IEnumerable<MasterPortfolio>> GetByMasterIdAsync(int masterId);
        Task AddAsync(MasterPortfolio portfolio);
        Task UpdateAsync(MasterPortfolio portfolio);
        Task DeleteAsync(int id);
    }
}