using Kursello.API.Middlewares;
using Kursello.Application;
using Kursello.Infrastructure;
using Kursello.Common.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.Extensions.FileProviders;
using Kursello.Infrastructure.Data;
using Kursello.Application.Common.Mapping; // 1. ДОБАВЛЕНО: Пространство имен для вашего резолвера
using Kursello.Application.Interfaces;     // <-- ДОБАВЛЕНО
using Kursello.Application.Services;
using Kursello.Domain.Interfaces; // <-- ДОБАВЛЕНО
using Microsoft.Extensions.Options;       // <-- ДОБАВЛЕНО
using Kursello.Infrastructure.Services;   // <-- ДОБАВЛЕНО

var builder = WebApplication.CreateBuilder(args);

// --- НАСТРОЙКА CORS (У ВАС УЖЕ ВСЕ ПРАВИЛЬНО) ---
var corsSettings = builder.Configuration.GetSection("Cors").Get<CorsSettings>();
var allowedOrigins = corsSettings?.AllowedOrigins ?? new[]
{
    "http://localhost:5173",
    "https://localhost:5173",
    "http://127.0.0.1:5173"
};

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod() // Эта строка разрешает POST, PUT, DELETE и т.д.
              .AllowCredentials()
              .WithExposedHeaders("Content-Disposition");
    });
});


// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();

// Configure Swagger with JWT support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Kursello API",
        Version = "v1",
        Description = "Web API for Kursello - platform connecting customers with masters",
        Contact = new OpenApiContact
        {
            Name = "Kursello Support",
            Email = "support@kursello.com"
        }
    });

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = @"JWT Authorization header using the Bearer scheme. 
                      Enter your token in the text input below.
                      Example: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
if (string.IsNullOrEmpty(jwtSettings.Secret))
{
    throw new InvalidOperationException("JWT Secret is not configured");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSettings.Secret)),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Configure Authorization
builder.Services.AddAuthorization();

// Configure settings
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<FileStorageSettings>(builder.Configuration.GetSection("FileStorageSettings"));
builder.Services.Configure<CorsSettings>(builder.Configuration.GetSection("Cors"));

// 2. ДОБАВЛЕНО: Регистрация резолвера для AutoMapper
builder.Services.AddScoped<ImageUrlResolver>();

// Add application layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// 3. ИСПРАВЛЕНО: Регистрация FileStorageService с настройками
builder.Services.AddSingleton<IFileStorageService>(provider =>
{
    var settings = provider.GetRequiredService<IOptions<FileStorageSettings>>().Value;
    var env = provider.GetRequiredService<IWebHostEnvironment>();
    var uploadPath = Path.Combine(env.ContentRootPath, settings.UploadPath);

    return new FileStorageService(
        uploadPath,
        settings.BaseUrl,
        settings.MaxFileSize,
        settings.AllowedImageExtensions);
});


// Configure static files for uploads
var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
if (!Directory.Exists(uploadsPath))
{
    Directory.CreateDirectory(uploadsPath);
    Directory.CreateDirectory(Path.Combine(uploadsPath, "avatars"));
    Directory.CreateDirectory(Path.Combine(uploadsPath, "orders"));
    Directory.CreateDirectory(Path.Combine(uploadsPath, "portfolio"));
}

// Add HTTP context accessor for accessing current user
builder.Services.AddHttpContextAccessor();

// Add response compression
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Kursello API v1");
        c.RoutePrefix = "swagger";
        c.DocumentTitle = "Kursello API Documentation";
        c.EnablePersistAuthorization();
    });
}

// --- ПРИМЕНЕНИЕ CORS MIDDLEWARE ---
// Этот вызов должен быть здесь, перед UseAuthentication/UseAuthorization
app.UseCors("AllowFrontend");


// Use response compression
app.UseResponseCompression();

// Use HTTPS redirection in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Serve static files from Uploads directory
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads",
    ServeUnknownFileTypes = true,
    OnPrepareResponse = ctx =>
    {
        // Cache static files for 1 hour
        ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=3600");
    }
});

// Use custom middlewares
app.UseCustomMiddlewares();

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// Root endpoint
app.MapGet("/", () => Results.Redirect("/swagger"));

app.MapControllers();

// Database initialization (optional - for first run)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        // Ensure database is created
        context.Database.EnsureCreated();

        Console.WriteLine("Database initialized successfully!");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while initializing the database.");
    }
}

Console.WriteLine("Kursello API is starting...");
Console.WriteLine($"Environment: {app.Environment.EnvironmentName}");
Console.WriteLine($"Database: {builder.Configuration.GetConnectionString("DefaultConnection")}");

app.Run();
