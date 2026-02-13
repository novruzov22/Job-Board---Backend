using Kursello.Domain.Entities;

namespace Kursello.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(int id);
        Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId);
        Task<IEnumerable<Order>> GetOpenOrdersAsync();
        Task<IEnumerable<Order>> GetByMasterIdAsync(int masterId);
        Task<IEnumerable<Order>> GetOrdersWithResponsesAsync(int customerId);
        Task<IEnumerable<Order>> SearchAsync(string? title, string? status, decimal? maxBudget);
        Task AddAsync(Order order);
        Task UpdateAsync(Order order);
        Task DeleteAsync(int id);
    }
}