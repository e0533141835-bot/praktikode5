using CV.Services;
using Scrutor; // נדרש כדי להשתמש ב-Decorate

namespace CV.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // 1. הוספת שירותי Caching
            builder.Services.AddMemoryCache(); // רישום IMemoryCache

            // 2. רישום מחלקת ה-Options
            builder.Services.Configure<GitHubOptions>(
                builder.Configuration.GetSection("GitHubOptions"));

            // 3. רישום ה-Service עם Decorator Pattern באמצעות Scrutor:
            builder.Services
                .AddScoped<IGitHubService, GitHubService>() // רישום המימוש הבסיסי (ללא Cache)
                .Decorate<IGitHubService, GitHubServiceCached>(); // עוטף את המימוש הבסיסי עם מחלקת ה-Caching

            // שאר הקוד הקיים של ברירת המחדל:
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            app.UseSwagger();
            app.UseSwaggerUI();
            // ... (שאר קוד ה-Pipeline)
            app.MapControllers();
            app.Run();
        }
    }
}