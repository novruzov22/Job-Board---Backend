using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Kursello.Application.Interfaces;
using Kursello.Application.DTOs;
using Kursello.Common.Models;
using System.Security.Claims; // <-- ДОБАВЛЕНО: для использования ClaimTypes

namespace Kursello.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("profile")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetProfile()
        {
            try
            {
                // ИСПРАВЛЕНО: Используем ClaimTypes.NameIdentifier для надежного получения ID
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var user = await _userService.GetUserByIdAsync(userId);
                return Ok(ApiResponse<UserDto>.Ok(user, "Profile retrieved successfully"));
            }
            catch (Exception ex)
            {
                return NotFound(ApiResponse<UserDto>.Fail(ex.Message));
            }
        }

        [HttpGet("masters")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<IEnumerable<MasterDto>>>> GetAllMasters()
        {
            try
            {
                var masters = await _userService.GetAllMastersAsync();
                return Ok(ApiResponse<IEnumerable<MasterDto>>.Ok(masters, "Masters retrieved successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<MasterDto>>.Fail(ex.Message));
            }
        }

        [HttpGet("masters/search")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<PagedResultDto<MasterDto>>>> SearchMasters([FromQuery] MasterSearchDto searchDto)
        {
            try
            {
                var result = await _userService.SearchMastersAsync(searchDto);
                return Ok(ApiResponse<PagedResultDto<MasterDto>>.Ok(result, "Masters search completed"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<PagedResultDto<MasterDto>>.Fail(ex.Message));
            }
        }

        [HttpGet("masters/{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<MasterDto>>> GetMasterById(int id)
        {
            try
            {
                var master = await _userService.GetMasterByIdAsync(id);
                return Ok(ApiResponse<MasterDto>.Ok(master, "Master retrieved successfully"));
            }
            catch (Exception ex)
            {
                return NotFound(ApiResponse<MasterDto>.Fail(ex.Message));
            }
        }

        [HttpPut("masters/{id}")]
        public async Task<ActionResult<ApiResponse<UserDto>>> UpdateMasterProfile(int id, UpdateMasterProfileDto dto)
        {
            try
            {
                // ИСПРАВЛЕНО: Используем ClaimTypes.NameIdentifier для надежного получения ID
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                
                if (id != currentUserId)
                {
                    return Forbid();
                }

                var user = await _userService.UpdateMasterProfileAsync(id, dto);
                
                return Ok(ApiResponse<UserDto>.Ok(user, "Master profile updated successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<UserDto>.Fail(ex.Message));
            }
        }

        [HttpPut("profile")]
        public async Task<ActionResult<ApiResponse<UserDto>>> UpdateProfile(UpdateUserDto updateUserDto)
        {
            try
            {
                // ИСПРАВЛЕНО: Используем ClaimTypes.NameIdentifier для надежного получения ID
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var user = await _userService.UpdateUserAsync(userId, updateUserDto);
                return Ok(ApiResponse<UserDto>.Ok(user, "Profile updated successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<UserDto>.Fail(ex.Message));
            }
        }

        [HttpPost("avatar")]
        public async Task<ActionResult<ApiResponse<string>>> UpdateAvatar(IFormFile avatar)
        {
            try
            {
                // ИСПРАВЛЕНО: Используем ClaimTypes.NameIdentifier для надежного получения ID
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var avatarUrl = await _userService.UpdateAvatarAsync(userId, avatar);
                return Ok(ApiResponse<string>.Ok(avatarUrl, "Avatar updated successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.Fail(ex.Message));
            }
        }

        [HttpPost("change-password")]
        public async Task<ActionResult<ApiResponse>> ChangePassword(ChangePasswordDto changePasswordDto)
        {
            try
            {
                // ИСПРАВЛЕНО: Используем ClaimTypes.NameIdentifier для надежного получения ID
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _userService.ChangePasswordAsync(userId, changePasswordDto);
                return Ok(ApiResponse.Ok("Password changed successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.Fail(ex.Message));
            }
        }
    }
}
