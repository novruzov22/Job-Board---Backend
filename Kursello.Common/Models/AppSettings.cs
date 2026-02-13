namespace Kursello.Common.Models
{
    public class AppSettings
    {
        public JwtSettings JwtSettings { get; set; } = new();
        public FileStorageSettings FileStorageSettings { get; set; } = new();
        public CorsSettings Cors { get; set; } = new();
    }
}