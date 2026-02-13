using Kursello.Application.Interfaces; // Добавлено
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Kursello.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class UploadsController : ControllerBase
    {
        // Убираем IWebHostEnvironment, так как FileService теперь управляет файлами
        private readonly IFileService _fileService;

        // Внедряем IFileService через конструктор
        public UploadsController(IFileService fileService)
        {
            _fileService = fileService;
        }

        // НОВЫЙ МЕТОД для загрузки изображений для заявок
        // Он будет доступен по адресу POST /api/Uploads
        [HttpPost]
        public async Task<IActionResult> UploadOrderImage(IFormFile file)
        {
            try
            {
                // Вызываем ваш сервис для сохранения файла в папку "orders"
                var filePath = await _fileService.SaveOrderImageAsync(file);

                // Возвращаем URL в формате, который ожидает фронтенд
                return Ok(new { url = filePath });
            }
            // Перехватываем ошибки валидации из FileService (размер, тип файла)
            catch (System.ComponentModel.DataAnnotations.ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Логируем ошибку на сервере (опционально, но рекомендуется)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        // Этот метод для получения файлов можно оставить, если он используется.
        // Он будет работать для файлов, сохраненных вашим FileService.
        [HttpGet("{*filePath}")]
        public IActionResult GetFile(string filePath)
        {
            try
            {
                // Логика получения файла... (остается без изменений)
                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
                var fullPath = Path.Combine(uploadsPath, filePath);

                if (!System.IO.File.Exists(fullPath))
                    return NotFound("File not found");

                var contentType = GetContentType(fullPath);
                var fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, contentType);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error retrieving file: {ex.Message}");
            }
        }

        private string GetContentType(string path)
        {
            var extension = Path.GetExtension(path).ToLowerInvariant();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };
        }
    }
}
