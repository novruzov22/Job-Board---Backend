using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Kursello.Application.Interfaces;
using Kursello.Application.DTOs;
using Kursello.Common.Models;
using System.Security.Claims; // 1. ДОБАВЛЕНО

namespace Kursello.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<OrderDto>>>> GetUserOrders()
        {
            try
            {
                // 2. ИСПРАВЛЕНО
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var orders = await _orderService.GetUserOrdersAsync(userId);
                return Ok(ApiResponse<IEnumerable<OrderDto>>.Ok(orders, "Orders retrieved successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<OrderDto>>.Fail(ex.Message));
            }
        }

        [HttpGet("open")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<IEnumerable<OrderDto>>>> GetOpenOrders()
        {
            try
            {
                var orders = await _orderService.GetOpenOrdersAsync();
                return Ok(ApiResponse<IEnumerable<OrderDto>>.Ok(orders, "Open orders retrieved successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<OrderDto>>.Fail(ex.Message));
            }
        }

        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<PagedResultDto<OrderDto>>>> SearchOrders([FromQuery] OrderSearchDto searchDto)
        {
            try
            {
                var result = await _orderService.SearchOrdersAsync(searchDto);
                return Ok(ApiResponse<PagedResultDto<OrderDto>>.Ok(result, "Orders search completed"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<PagedResultDto<OrderDto>>.Fail(ex.Message));
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> GetOrderById(int id)
        {
            try
            {
                var order = await _orderService.GetOrderByIdAsync(id);
                return Ok(ApiResponse<OrderDto>.Ok(order, "Order retrieved successfully"));
            }
            catch (Exception ex)
            {
                return NotFound(ApiResponse<OrderDto>.Fail(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<OrderDto>>> CreateOrder(CreateOrderDto createOrderDto)
        {
            try
            {
                // 2. ИСПРАВЛЕНО
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var order = await _orderService.CreateOrderAsync(userId, createOrderDto);
                return Ok(ApiResponse<OrderDto>.Ok(order, "Order created successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<OrderDto>.Fail(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> UpdateOrder(int id, UpdateOrderDto updateOrderDto)
        {
            try
            {
                var order = await _orderService.UpdateOrderAsync(id, updateOrderDto);
                return Ok(ApiResponse<OrderDto>.Ok(order, "Order updated successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<OrderDto>.Fail(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> DeleteOrder(int id)
        {
            try
            {
                // 2. ИСПРАВЛЕНО
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _orderService.DeleteOrderAsync(id, userId);
                return Ok(ApiResponse.Ok("Order deleted successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }

        [HttpPost("{id}/responses")]
        public async Task<ActionResult<ApiResponse<OrderResponseDto>>> RespondToOrder(int id, CreateOrderResponseDto responseDto)
        {
            try
            {
                // 2. ИСПРАВЛЕНО
                var masterId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var response = await _orderService.RespondToOrderAsync(id, masterId, responseDto);
                return Ok(ApiResponse<OrderResponseDto>.Ok(response, "Response submitted successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<OrderResponseDto>.Fail(ex.Message));
            }
        }

        [HttpPost("{id}/accept-master/{responseId}")]
        public async Task<ActionResult<ApiResponse>> AcceptMaster(int id, int responseId)
        {
            try
            {
                // 2. ИСПРАВЛЕНО
                var customerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _orderService.AcceptMasterAsync(id, responseId, customerId);
                return Ok(ApiResponse.Ok("Master accepted successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }

        [HttpPost("{id}/cancel")]
        public async Task<ActionResult<ApiResponse>> CancelOrder(int id)
        {
            try
            {
                // 2. ИСПРАВЛЕНО
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _orderService.CancelOrderAsync(id, userId);
                return Ok(ApiResponse.Ok("Order cancelled successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }

        [HttpPost("{id}/complete")]
        public async Task<ActionResult<ApiResponse>> CompleteOrder(int id)
        {
            try
            {
                // 2. ИСПРАВЛЕНО
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _orderService.CompleteOrderAsync(id, userId);
                return Ok(ApiResponse.Ok("Order completed successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }
    }
}
