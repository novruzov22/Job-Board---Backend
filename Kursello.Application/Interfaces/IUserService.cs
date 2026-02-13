using Kursello.Application.DTOs;
using Microsoft.AspNetCore.Http;

namespace Kursello.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<MasterDto?> GetMasterByIdAsync(int id);
        Task<IEnumerable<MasterDto>> GetAllMastersAsync();
        Task<PagedResultDto<MasterDto>> SearchMastersAsync(MasterSearchDto searchDto);
        Task<UserDto> CreateUserAsync(CreateUserDto createUserDto);
        Task<UserDto> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
        Task<bool> DeleteUserAsync(int id);
        Task<string> UpdateAvatarAsync(int userId, IFormFile avatarFile);
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);

        // --- ДОБАВЬТЕ ЭТУ СТРОКУ ---
        Task<UserDto> UpdateMasterProfileAsync(int userId, UpdateMasterProfileDto dto);
    }
}