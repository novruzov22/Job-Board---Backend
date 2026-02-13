using AutoMapper;
using Kursello.Application.DTOs;
using Kursello.Application.Interfaces;
using Kursello.Domain.Entities;
using Kursello.Domain.Interfaces;
using Kursello.Common.Exceptions;
using Kursello.Common.Helpers;
using Kursello.Common.Models;
using Microsoft.Extensions.Options;
using ValidationException = Kursello.Common.Exceptions.ValidationException;
using UnauthorizedException = Kursello.Common.Exceptions.UnauthorizedException;
using NotFoundException = Kursello.Common.Exceptions.NotFoundException;

namespace Kursello.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMasterRepository _masterRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly JwtSettings _jwtSettings;
        private readonly IMapper _mapper;

        public AuthService(
            IUserRepository userRepository,
            IMasterRepository masterRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IOptions<JwtSettings> jwtSettings,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _masterRepository = masterRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _jwtSettings = jwtSettings.Value;
            _mapper = mapper;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto, string ipAddress)
        {
            var user = await _userRepository.GetByEmailAsync(loginDto.Email) 
                     ?? await _masterRepository.GetByEmailAsync(loginDto.Email);
            
            if (user == null || !PasswordHelper.VerifyPassword(loginDto.Password, user.PasswordHash))
                throw new UnauthorizedException("Invalid email or password");

            var jwtToken = JwtHelper.GenerateJwtToken(user.Id, user.Email, _jwtSettings.Secret, _jwtSettings.TokenExpirationMinutes);
            var refreshToken = GenerateRefreshToken(ipAddress);

            // ВРЕМЕННО ЗАКОММЕНТИРОВАНО - Revoke old refresh tokens
            // await _refreshTokenRepository.RevokeAllForUserAsync(user.Id, ipAddress);

            // Save new refresh token
            refreshToken.UserId = user.Id;
            await _refreshTokenRepository.AddAsync(refreshToken);

            var response = _mapper.Map<AuthResponseDto>(user);
            response.JwtToken = jwtToken;
            response.RefreshToken = refreshToken.Token;
            response.TokenExpiration = DateTime.UtcNow.AddMinutes(_jwtSettings.TokenExpirationMinutes);
            response.IsMaster = user is Master;

            if (user is Master masterUser)
            {
                response.Specialization = masterUser.Specialization;
            }

            return response;
        }

        public async Task<AuthResponseDto> RegisterAsync(CreateUserDto createUserDto, string ipAddress)
        {
            var existingUser = await _userRepository.GetByEmailAsync(createUserDto.Email);
            if (existingUser != null)
                throw new ValidationException("User with this email already exists");

            User newUser;
            if (createUserDto.IsMaster)
            {
                var master = _mapper.Map<Master>(createUserDto);
                master.PasswordHash = PasswordHelper.HashPassword(createUserDto.Password);
                await _masterRepository.AddAsync(master);
                newUser = master;
            }
            else
            {
                var user = _mapper.Map<User>(createUserDto);
                user.PasswordHash = PasswordHelper.HashPassword(createUserDto.Password);
                await _userRepository.AddAsync(user);
                newUser = user;
            }

            var jwtToken = JwtHelper.GenerateJwtToken(newUser.Id, newUser.Email, _jwtSettings.Secret, _jwtSettings.TokenExpirationMinutes);
            var refreshToken = GenerateRefreshToken(ipAddress);

            refreshToken.UserId = newUser.Id;
            await _refreshTokenRepository.AddAsync(refreshToken);

            var response = _mapper.Map<AuthResponseDto>(newUser);
            response.JwtToken = jwtToken;
            response.RefreshToken = refreshToken.Token;
            response.TokenExpiration = DateTime.UtcNow.AddMinutes(_jwtSettings.TokenExpirationMinutes);
            response.IsMaster = newUser is Master;

            if (newUser is Master masterUser)
            {
                response.Specialization = masterUser.Specialization;
            }

            return response;
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string token, string ipAddress)
        {
            var refreshToken = await _refreshTokenRepository.GetByTokenAsync(token);
            if (refreshToken == null || refreshToken.Expires <= DateTime.UtcNow)
                throw new UnauthorizedException("Invalid refresh token");

            // Revoke current token
            refreshToken.Revoked = DateTime.UtcNow;
            refreshToken.RevokedByIp = ipAddress;
            await _refreshTokenRepository.UpdateAsync(refreshToken);

            // Generate new tokens
            var newJwtToken = JwtHelper.GenerateJwtToken(refreshToken.User.Id, refreshToken.User.Email, _jwtSettings.Secret, _jwtSettings.TokenExpirationMinutes);
            var newRefreshToken = GenerateRefreshToken(ipAddress);

            newRefreshToken.UserId = refreshToken.UserId;
            await _refreshTokenRepository.AddAsync(newRefreshToken);

            var response = _mapper.Map<AuthResponseDto>(refreshToken.User);
            response.JwtToken = newJwtToken;
            response.RefreshToken = newRefreshToken.Token;
            response.TokenExpiration = DateTime.UtcNow.AddMinutes(_jwtSettings.TokenExpirationMinutes);
            response.IsMaster = refreshToken.User is Master;

            if (refreshToken.User is Master masterUser)
            {
                response.Specialization = masterUser.Specialization;
            }

            return response;
        }

        public async Task<bool> RevokeTokenAsync(string token, string ipAddress)
        {
            var refreshToken = await _refreshTokenRepository.GetByTokenAsync(token);
            if (refreshToken == null || refreshToken.Expires <= DateTime.UtcNow)
                return false;

            refreshToken.Revoked = DateTime.UtcNow;
            refreshToken.RevokedByIp = ipAddress;
            await _refreshTokenRepository.UpdateAsync(refreshToken);

            return true;
        }

        public async Task<bool> LogoutAsync(int userId, string ipAddress)
        {
            await _refreshTokenRepository.RevokeAllForUserAsync(userId, ipAddress);
            return true;
        }

        private RefreshToken GenerateRefreshToken(string ipAddress)
        {
            return new RefreshToken
            {
                Token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"),
                Expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                Created = DateTime.UtcNow,
                CreatedByIp = ipAddress
            };
        }
    }
}