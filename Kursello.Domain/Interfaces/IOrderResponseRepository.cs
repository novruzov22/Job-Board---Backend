using Kursello.Domain.Entities;

namespace Kursello.Domain.Interfaces
{
    public interface IOrderResponseRepository
    {
        Task<OrderResponse?> GetByIdAsync(int id);
        Task<IEnumerable<OrderResponse>> GetByOrderIdAsync(int orderId);
        Task<IEnumerable<OrderResponse>> GetByMasterIdAsync(int masterId);
        Task<OrderResponse?> GetByOrderAndMasterAsync(int orderId, int masterId);
        Task AddAsync(OrderResponse response);
        Task UpdateAsync(OrderResponse response);
        Task DeleteAsync(int id);
    }
}