using Kursello.Application.DTOs;

namespace Kursello.Application.Interfaces
{
    public interface IOrderResponseService
    {
        Task<OrderResponseDto?> GetResponseByIdAsync(int id);
        Task<IEnumerable<OrderResponseDto>> GetOrderResponsesAsync(int orderId);
        Task<IEnumerable<OrderResponseDto>> GetMasterResponsesAsync(int masterId);
        Task<bool> WithdrawResponseAsync(int responseId, int masterId);
    }
}