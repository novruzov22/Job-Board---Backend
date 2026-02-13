using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Kursello.Application.DTOs;
using Kursello.Application.Interfaces;
using Kursello.Domain.Entities;
using Kursello.Domain.Interfaces;
using Kursello.Common.Exceptions;
using Kursello.Common.Helpers;
using Microsoft.AspNetCore.Http;
using ValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace Kursello.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMasterRepository _masterRepository;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public UserService(
            IUserRepository userRepository,
            IMasterRepository masterRepository,
            IFileService fileService,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _masterRepository = masterRepository;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return _mapper.Map<UserDto>(user);
        }

        public async Task<MasterDto?> GetMasterByIdAsync(int id)
        {
            var master = await _masterRepository.GetByIdAsync(id);
            return _mapper.Map<MasterDto>(master);
        }

        public async Task<IEnumerable<MasterDto>> GetAllMastersAsync()
        {
            var masters = await _masterRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<MasterDto>>(masters);
        }

        public async Task<PagedResultDto<MasterDto>> SearchMastersAsync(MasterSearchDto searchDto)
        {
            var masters = await _masterRepository.SearchAsync(
                searchDto.Specialization,
                searchDto.Name,
                searchDto.MinRating,
                searchDto.MinExperience);

            var totalCount = masters.Count();
            var pagedMasters = masters
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToList();

            return new PagedResultDto<MasterDto>
            {
                Items = _mapper.Map<List<MasterDto>>(pagedMasters),
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize
            };
        }

        public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
        {
            var existingUser = await _userRepository.GetByEmailAsync(createUserDto.Email);
            if (existingUser != null)
                throw new ValidationException("User with this email already exists");

            if (createUserDto.IsMaster)
            {
                var master = _mapper.Map<Master>(createUserDto);
                master.PasswordHash = PasswordHelper.HashPassword(createUserDto.Password);
                await _masterRepository.AddAsync(master);
                return _mapper.Map<UserDto>(master);
            }
            else
            {
                var user = _mapper.Map<User>(createUserDto);
                user.PasswordHash = PasswordHelper.HashPassword(createUserDto.Password);
                await _userRepository.AddAsync(user);
                return _mapper.Map<UserDto>(user);
            }
        }

        public async Task<UserDto> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new NotFoundException("User not found");

            _mapper.Map(updateUserDto, user);
            await _userRepository.UpdateAsync(user);

            return _mapper.Map<UserDto>(user);
        }

        // --- Реализация метода обновления профиля мастера ---
        public async Task<UserDto> UpdateMasterProfileAsync(int userId, UpdateMasterProfileDto dto)
        {
            // Получаем сущность мастера из репозитория
            var master = await _masterRepository.GetByIdAsync(userId);
            
            if (master == null)
            {
                throw new NotFoundException("Master not found");
            }

            // Обновляем поля
            master.Specialization = dto.Specialization;
            master.ExperienceYears = dto.ExperienceYears;
            master.Description = dto.Description;

            // Сохраняем изменения
            await _masterRepository.UpdateAsync(master);

            // Возвращаем обновленные данные
            return _mapper.Map<UserDto>(master);
        }
        // ---------------------------------------------------

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return false;

            await _userRepository.DeleteAsync(id);
            return true;
        }

        public async Task<string> UpdateAvatarAsync(int userId, IFormFile avatarFile)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found");

            var avatarUrl = await _fileService.SaveAvatarAsync(avatarFile);
            
            // Delete old avatar if exists
            if (!string.IsNullOrEmpty(user.AvatarUrl))
            {
                await _fileService.DeleteFileAsync(user.AvatarUrl);
            }

            user.AvatarUrl = avatarUrl;
            await _userRepository.UpdateAsync(user);

            return _fileService.GetFileUrl(avatarUrl);
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found");

            if (!PasswordHelper.VerifyPassword(changePasswordDto.CurrentPassword, user.PasswordHash))
                throw new ValidationException("Current password is incorrect");

            user.PasswordHash = PasswordHelper.HashPassword(changePasswordDto.NewPassword);
            await _userRepository.UpdateAsync(user);

            return true;
        }
    }
}
