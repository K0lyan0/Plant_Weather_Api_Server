using PlantWeatherApiServer.Services;
using System.Text.Json.Serialization;
using PlantWeatherApiServer.EntityData;
//using PlantWeatherApiServer.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace PlantWeatherApiServer;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateSlimBuilder(args);

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped<DatabaseTestService>();




        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddOpenApi();

        // Конфигурация pipeline


        var app = builder.Build();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "OpenAPI V1");
        });

        // Создание директории для изображений
        var imagesPath = app.Configuration["Storage:ImagesPath"] ?? "wwwroot/images";
        if (!Directory.Exists(imagesPath))
        {
            Directory.CreateDirectory(imagesPath);
        }

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/openapi/v1.json", "OpenAPI V1");
            });
        }

        // Инициализация базы данных (только в режиме разработки)
        if (app.Environment.IsDevelopment())
        {
            using (var scope = app.Services.CreateScope())
            {
                var dbService = scope.ServiceProvider.GetRequiredService<DatabaseTestService>();
                await dbService.DeleteDatabaseAsync();
                await dbService.SetupDatabaseWithSeedDataAsync();
            }
        }

        await app.RunAsync();
    }
}


