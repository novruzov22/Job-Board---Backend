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
    public class OrderResponsesController : ControllerBase
    {
        private readonly IOrderResponseService _orderResponseService;

        public OrderResponsesController(IOrderResponseService orderResponseService)
        {
            _orderResponseService = orderResponseService;
        }

        [HttpGet("order/{orderId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<OrderResponseDto>>>> GetOrderResponses(int orderId)
        {
            try
            {
                var responses = await _orderResponseService.GetOrderResponsesAsync(orderId);
                return Ok(ApiResponse<IEnumerable<OrderResponseDto>>.Ok(responses, "Order responses retrieved successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<OrderResponseDto>>.Fail(ex.Message));
            }
        }

        [HttpGet("my-responses")]
        public async Task<ActionResult<ApiResponse<IEnumerable<OrderResponseDto>>>> GetMyResponses()
        {
            try
            {
                // 2. ИСПРАВЛЕНО
                var masterId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var responses = await _orderResponseService.GetMasterResponsesAsync(masterId);
                return Ok(ApiResponse<IEnumerable<OrderResponseDto>>.Ok(responses, "Your responses retrieved successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<OrderResponseDto>>.Fail(ex.Message));
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<OrderResponseDto>>> GetResponseById(int id)
        {
            try
            {
                var response = await _orderResponseService.GetResponseByIdAsync(id);
                return Ok(ApiResponse<OrderResponseDto>.Ok(response, "Response retrieved successfully"));
            }
            catch (Exception ex)
            {
                return NotFound(ApiResponse<OrderResponseDto>.Fail(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> WithdrawResponse(int id)
        {
            try
            {
                // 2. ИСПРАВЛЕНО
                var masterId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _orderResponseService.WithdrawResponseAsync(id, masterId);
                return Ok(ApiResponse.Ok("Response withdrawn successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }
    }
}
