using Microsoft.Extensions.FileProviders;

namespace Kursello.API
{
    public static class StaticFilesConfiguration
    {
        public static IServiceCollection AddStaticFilesConfiguration(this IServiceCollection services)
        {
            // Ensure Uploads directory exists
            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
                
                // Create subdirectories
                Directory.CreateDirectory(Path.Combine(uploadsPath, "avatars"));
                Directory.CreateDirectory(Path.Combine(uploadsPath, "orders"));
                Directory.CreateDirectory(Path.Combine(uploadsPath, "portfolio"));
            }

            return services;
        }
    }
}