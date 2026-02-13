using AutoMapper;
using Kursello.Application.DTOs;
using Kursello.Application.Interfaces;
using Kursello.Domain.Entities;

namespace Kursello.Application.Common.Mapping
{
    public class ImageUrlResolver : IValueResolver<Order, OrderDto, string?>
    {
        private readonly IFileService _fileService;

        public ImageUrlResolver(IFileService fileService)
        {
            _fileService = fileService;
        }

        public string? Resolve(Order source, OrderDto destination, string? destMember, ResolutionContext context)
        {
            // Если у заказа нет пути к изображению, возвращаем null
            if (string.IsNullOrEmpty(source.ImageUrl))
            {
                return null;
            }

            // Используем ваш FileService, чтобы получить полный URL
            // (Этот метод у вас уже должен быть, судя по коду)
            return _fileService.GetFileUrl(source.ImageUrl);
        }
    }
}