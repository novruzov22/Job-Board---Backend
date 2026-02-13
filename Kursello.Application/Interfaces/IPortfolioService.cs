using Kursello.Application.DTOs;

namespace Kursello.Application.Interfaces
{
    public interface IPortfolioService
    {
        Task<PortfolioItemDto?> GetPortfolioItemByIdAsync(int id);
        Task<IEnumerable<PortfolioItemDto>> GetMasterPortfolioAsync(int masterId);
        Task<PortfolioItemDto> AddPortfolioItemAsync(int masterId, CreatePortfolioItemDto createPortfolioItemDto);
        Task<PortfolioItemDto> UpdatePortfolioItemAsync(int itemId, UpdatePortfolioItemDto updatePortfolioItemDto);
        Task<bool> DeletePortfolioItemAsync(int itemId, int masterId);
    }
}