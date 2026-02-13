using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Kursello.Domain.Interfaces;
using Kursello.Infrastructure.Repositories;
using Kursello.Infrastructure.Services;
using Kursello.Infrastructure.Data;
using Kursello.Common.Models;

namespace Kursello.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Database
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly("Kursello.Infrastructure")));

            // Repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IMasterRepository, MasterRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderResponseRepository, OrderResponseRepository>();
            services.AddScoped<IMasterPortfolioRepository, MasterPortfolioRepository>();
            services.AddScoped<IMessageRepository, MessageRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

            // Infrastructure Services
            services.AddScoped<IFileStorageService>(provider =>
            {
                var settings = configuration.GetSection("FileStorageSettings").Get<FileStorageSettings>();
                return new FileStorageService(
                    Path.Combine(Directory.GetCurrentDirectory(), settings?.UploadPath ?? "Uploads"),
                    settings?.BaseUrl ?? "https://localhost:7001/uploads",
                    settings?.MaxFileSize ?? 10 * 1024 * 1024,
                    settings?.AllowedImageExtensions ?? new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" });
            });

            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IJwtService, JwtService>();

            return services;
        }
    }
}