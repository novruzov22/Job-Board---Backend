using Microsoft.Extensions.DependencyInjection;

namespace Kursello.Application.Mappings
{
    public static class AutoMapperServiceExtensions
    {
        public static IServiceCollection AddApplicationMappings(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(MappingProfile));
            return services;
        }
    }
}