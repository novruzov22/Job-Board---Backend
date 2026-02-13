namespace Kursello.Common.Models
{
    public class FileStorageSettings
    {
        public string UploadPath { get; set; } = "Uploads";
        public string BaseUrl { get; set; } = "https://localhost:7001/uploads";
        public long MaxFileSize { get; set; } = 10 * 1024 * 1024; // 10MB
        public string[] AllowedImageExtensions { get; set; } = 
            { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
    }
}