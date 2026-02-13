using System.ComponentModel.DataAnnotations;
using Kursello.Domain.Interfaces;
using Kursello.Common.Helpers;
using Kursello.Common.Exceptions;
using ValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace Kursello.Infrastructure.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly string _uploadPath;
        private readonly string _baseUrl;
        private readonly long _maxFileSize;
        private readonly string[] _allowedExtensions;

        public FileStorageService(string uploadPath, string baseUrl, long maxFileSize, string[] allowedExtensions)
        {
            _uploadPath = uploadPath;
            _baseUrl = baseUrl;
            _maxFileSize = maxFileSize;
            _allowedExtensions = allowedExtensions;

            // Ensure upload directory exists
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }

        public async Task<string> SaveFileAsync(Stream fileStream, string fileName, string folder)
        {
            if (fileStream.Length > _maxFileSize)
                throw new ValidationException($"File size exceeds maximum allowed size of {_maxFileSize / 1024 / 1024}MB");

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
                throw new ValidationException($"File type not allowed. Allowed types: {string.Join(", ", _allowedExtensions)}");

            var safeFileName = FileHelper.GenerateFileName(fileName);
            var folderPath = Path.Combine(_uploadPath, folder);
            var filePath = Path.Combine(folderPath, safeFileName);

            // Ensure folder exists
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            using (var file = new FileStream(filePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(file);
            }

            return Path.Combine(folder, safeFileName).Replace("\\", "/");
        }

        public async Task<bool> DeleteFileAsync(string filePath)
        {
            var fullPath = Path.Combine(_uploadPath, filePath);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return true;
            }
            return false;
        }

        public string GetFileUrl(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return string.Empty;

            return $"{_baseUrl}/{filePath}";
        }
    }
}