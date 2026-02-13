using Microsoft.Extensions.DependencyInjection;
using Kursello.Application.Interfaces;
using Kursello.Application.Services;
using Kursello.Application.Mappings;

namespace Kursello.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Services
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<IPortfolioService, PortfolioService>();
            services.AddScoped<IOrderResponseService, OrderResponseService>();
            services.AddScoped<IFileService, FileService>();

            // AutoMapper
            services.AddApplicationMappings();

            return services;
        }
    }
}