using System.ComponentModel.DataAnnotations;
using Kursello.Application.Interfaces;
using Kursello.Domain.Interfaces;
using Kursello.Common.Exceptions;
using Kursello.Common.Helpers;
using Microsoft.AspNetCore.Http;
using ValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace Kursello.Application.Services
{
    public class FileService : IFileService
    {
        private readonly IFileStorageService _fileStorageService;

        public FileService(IFileStorageService fileStorageService)
        {
            _fileStorageService = fileStorageService;
        }

        public async Task<string> SaveOrderImageAsync(IFormFile imageFile)
        {
            ValidateImageFile(imageFile);
            return await _fileStorageService.SaveFileAsync(
                imageFile.OpenReadStream(), 
                imageFile.FileName, 
                "orders");
        }

        public async Task<string> SaveAvatarAsync(IFormFile avatarFile)
        {
            ValidateImageFile(avatarFile);
            return await _fileStorageService.SaveFileAsync(
                avatarFile.OpenReadStream(), 
                avatarFile.FileName, 
                "avatars");
        }

        public async Task<string> SavePortfolioImageAsync(IFormFile imageFile)
        {
            ValidateImageFile(imageFile);
            return await _fileStorageService.SaveFileAsync(
                imageFile.OpenReadStream(), 
                imageFile.FileName, 
                "portfolio");
        }

        public async Task<bool> DeleteFileAsync(string filePath)
        {
            return await _fileStorageService.DeleteFileAsync(filePath);
        }

        public string GetFileUrl(string filePath)
        {
            return _fileStorageService.GetFileUrl(filePath);
        }

        private void ValidateImageFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ValidationException("File is required");

            if (!FileHelper.IsImageFile(file.FileName))
                throw new ValidationException("Only image files are allowed");

            if (file.Length > 10 * 1024 * 1024) // 10MB
                throw new ValidationException("File size must be less than 10MB");
        }
    }
}