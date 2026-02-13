using Microsoft.AspNetCore.Http;

namespace Kursello.Application.Interfaces
{
    public interface IFileService
    {
        Task<string> SaveOrderImageAsync(IFormFile imageFile);
        Task<string> SaveAvatarAsync(IFormFile avatarFile);
        Task<string> SavePortfolioImageAsync(IFormFile imageFile);
        Task<bool> DeleteFileAsync(string filePath);
        string GetFileUrl(string filePath);
    }
}