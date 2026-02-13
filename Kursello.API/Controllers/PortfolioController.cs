using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Kursello.Application.Interfaces;
using Kursello.Application.DTOs;
using Kursello.Common.Models;

namespace Kursello.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PortfolioController : ControllerBase
    {
        private readonly IPortfolioService _portfolioService;

        public PortfolioController(IPortfolioService portfolioService)
        {
            _portfolioService = portfolioService;
        }

        [HttpGet("master/{masterId}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<IEnumerable<PortfolioItemDto>>>> GetMasterPortfolio(int masterId)
        {
            try
            {
                var portfolio = await _portfolioService.GetMasterPortfolioAsync(masterId);
                return Ok(ApiResponse<IEnumerable<PortfolioItemDto>>.Ok(portfolio, "Portfolio retrieved successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<PortfolioItemDto>>.Fail(ex.Message));
            }
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<PortfolioItemDto>>> GetPortfolioItem(int id)
        {
            try
            {
                var item = await _portfolioService.GetPortfolioItemByIdAsync(id);
                return Ok(ApiResponse<PortfolioItemDto>.Ok(item, "Portfolio item retrieved successfully"));
            }
            catch (Exception ex)
            {
                return NotFound(ApiResponse<PortfolioItemDto>.Fail(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<PortfolioItemDto>>> AddPortfolioItem(CreatePortfolioItemDto createPortfolioItemDto)
        {
            try
            {
                var masterId = int.Parse(User.FindFirst("nameid")?.Value ?? "0");
                var item = await _portfolioService.AddPortfolioItemAsync(masterId, createPortfolioItemDto);
                return Ok(ApiResponse<PortfolioItemDto>.Ok(item, "Portfolio item added successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<PortfolioItemDto>.Fail(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<PortfolioItemDto>>> UpdatePortfolioItem(int id, UpdatePortfolioItemDto updatePortfolioItemDto)
        {
            try
            {
                var item = await _portfolioService.UpdatePortfolioItemAsync(id, updatePortfolioItemDto);
                return Ok(ApiResponse<PortfolioItemDto>.Ok(item, "Portfolio item updated successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<PortfolioItemDto>.Fail(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> DeletePortfolioItem(int id)
        {
            try
            {
                var masterId = int.Parse(User.FindFirst("nameid")?.Value ?? "0");
                await _portfolioService.DeletePortfolioItemAsync(id, masterId);
                return Ok(ApiResponse.Ok("Portfolio item deleted successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }
    }
}