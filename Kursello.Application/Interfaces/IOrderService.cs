using Kursello.Application.DTOs;

namespace Kursello.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto?> GetOrderByIdAsync(int id);
        Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int userId);
        Task<IEnumerable<OrderDto>> GetOpenOrdersAsync();
        Task<IEnumerable<OrderDto>> GetMasterOrdersAsync(int masterId);
        Task<PagedResultDto<OrderDto>> SearchOrdersAsync(OrderSearchDto searchDto);
        Task<OrderDto> CreateOrderAsync(int customerId, CreateOrderDto createOrderDto);
        Task<OrderDto> UpdateOrderAsync(int orderId, UpdateOrderDto updateOrderDto);
        Task<bool> DeleteOrderAsync(int orderId, int userId);
        Task<OrderResponseDto> RespondToOrderAsync(int orderId, int masterId, CreateOrderResponseDto responseDto);
        Task<bool> AcceptMasterAsync(int orderId, int responseId, int customerId);
        Task<bool> CancelOrderAsync(int orderId, int userId);
        Task<bool> CompleteOrderAsync(int orderId, int userId);
    }
}