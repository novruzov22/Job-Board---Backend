using Microsoft.AspNetCore.Mvc;
using Kursello.Application.Interfaces;
using Kursello.Application.DTOs;
using Kursello.Common.Models;

namespace Kursello.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register(CreateUserDto createUserDto)
        {
            try
            {
                var ipAddress = GetIpAddress();
                var result = await _authService.RegisterAsync(createUserDto, ipAddress);
                return Ok(ApiResponse<AuthResponseDto>.Ok(result, "User registered successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<AuthResponseDto>.Fail(ex.Message));
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(LoginDto loginDto)
        {
            try
            {
                var ipAddress = GetIpAddress();
                var result = await _authService.LoginAsync(loginDto, ipAddress);
                return Ok(ApiResponse<AuthResponseDto>.Ok(result, "Login successful"));
            }
            catch (Exception ex)
            {
                return Unauthorized(ApiResponse<AuthResponseDto>.Fail(ex.Message));
            }
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> RefreshToken(RefreshTokenRequestDto request)
        {
            try
            {
                var ipAddress = GetIpAddress();
                var result = await _authService.RefreshTokenAsync(request.RefreshToken, ipAddress);
                return Ok(ApiResponse<AuthResponseDto>.Ok(result, "Token refreshed successfully"));
            }
            catch (Exception ex)
            {
                return Unauthorized(ApiResponse<AuthResponseDto>.Fail(ex.Message));
            }
        }

        [HttpPost("revoke-token")]
        public async Task<ActionResult<ApiResponse>> RevokeToken(RefreshTokenRequestDto request)
        {
            try
            {
                var ipAddress = GetIpAddress();
                var result = await _authService.RevokeTokenAsync(request.RefreshToken, ipAddress);
                return Ok(ApiResponse.Ok("Token revoked successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }

        [HttpPost("logout")]
        public async Task<ActionResult<ApiResponse>> Logout()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("nameid")?.Value ?? "0");
                var ipAddress = GetIpAddress();
                await _authService.LogoutAsync(userId, ipAddress);
                return Ok(ApiResponse.Ok("Logged out successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }

        private string GetIpAddress()
        {
            if (Request.Headers.ContainsKey("X-Forwarded-For"))
                return Request.Headers["X-Forwarded-For"]!;
            else
                return HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "unknown";
        }
    }
}