using PlantWeatherApiServer.EntityData;
using PlantWeatherApiServer.EntityData.Entities;
using Microsoft.EntityFrameworkCore;

namespace PlantWeatherApiServer.Services;

public class DatabaseTestService
{
    private readonly ApplicationDbContext _context;

    public DatabaseTestService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Создание базы данных
    /// </summary>
    public async Task CreateDatabaseAsync()
    {
        await _context.Database.EnsureCreatedAsync();
    }

    /// <summary>
    /// Удаление базы данных
    /// </summary>
    public async Task DeleteDatabaseAsync()
    {
        await _context.Database.EnsureDeletedAsync();
    }

    /// <summary>
    /// Заполнение базы данных тестовыми данными
    /// </summary>
    public async Task SeedDatabaseAsync()
    {
        try
        {
            // Проверяем, есть ли уже данные
            if (await _context.Controllers.AnyAsync())
            {
                return; // База уже заполнена
            }
        }
        catch (Exception)
        {
            // Если таблицы не существуют, продолжаем заполнение
            // Это нормально при первом запуске
        }

        // Создаем тестовые регионы
        var regions = new List<RegionInfo>
    {
        new RegionInfo
        {
            Description = "Городской парк"
        },
        new RegionInfo
        {
            Description = "Сельскохозяйственная зона"
        },
        new RegionInfo
        {
            Description = "Теплица №1"
        }
    };

        _context.Regions.AddRange(regions);
        await _context.SaveChangesAsync();

        // Создаем тестовые контроллеры с привязкой к регионам
        var controllers = new List<ControllerInfo>
    {
        new ControllerInfo
        {
            Model = "ESP32-CAM",
            IPAddress = "192.168.1.101",
            Longitude = 55.7558,
            Latitude = 37.6173,
            RegionId = regions[0].Id // Привязка к первому региону
        },
        new ControllerInfo
        {
            Model = "Raspberry Pi 4",
            IPAddress = "192.168.1.102",
            Longitude = 59.9343,
            Latitude = 30.3351,
            RegionId = regions[1].Id // Привязка ко второму региону
        },
        new ControllerInfo
        {
            Model = "Arduino Uno",
            IPAddress = "192.168.1.103",
            Longitude = 56.8389,
            Latitude = 60.6057,
            RegionId = regions[2].Id // Привязка к третьему региону
        },
        new ControllerInfo
        {
            Model = "ESP8266",
            IPAddress = "192.168.1.104",
            Longitude = 55.0084,
            Latitude = 82.9357,
            RegionId = regions[0].Id // Привязка к первому региону
        }
    };

        _context.Controllers.AddRange(controllers);
        await _context.SaveChangesAsync();

        // Создаем тестовые данные сенсоров
        var sensorDataList = new List<SensorData>
    {
        new SensorData
        {
            ControllerId = controllers[0].Id,
            Temperature = 23.5,
            HumidityAir = 45.2,
            HumiditySoil = 60.8,
            Pressure = 1013.25,
            Illuminance = 500.0
        },
        new SensorData
        {
            ControllerId = controllers[0].Id,
            Temperature = 24.1,
            HumidityAir = 44.8,
            HumiditySoil = 59.5,
            Pressure = 1012.80,
            Illuminance = 550.0
        },
        new SensorData
        {
            ControllerId = controllers[1].Id,
            Temperature = 18.7,
            HumidityAir = 65.3,
            HumiditySoil = 75.2,
            Pressure = 1009.50,
            Illuminance = 300.0
        },
        new SensorData
        {
            ControllerId = controllers[2].Id,
            Temperature = 26.3,
            HumidityAir = 35.7,
            HumiditySoil = 45.9,
            Pressure = 1015.10,
            Illuminance = 800.0
        }
    };

        _context.SensorData.AddRange(sensorDataList);
        await _context.SaveChangesAsync();

        // Создаем тестовые логи
        var logs = new List<LogInfo>
    {
        new LogInfo
        {
            ControllerId = controllers[0].Id,
            Status = "Success",
            LogText = "Device started successfully"
        },
        new LogInfo
        {
            ControllerId = controllers[1].Id,
            Status = "Warning",
            LogText = "High humidity detected"
        },
        new LogInfo
        {
            ControllerId = controllers[2].Id,
            Status = "Error",
            LogText = "Sensor reading timeout"
        },
        new LogInfo
        {
            ControllerId = controllers[3].Id,
            Status = "Info",
            LogText = "Firmware update completed"
        }
    };

        _context.Logs.AddRange(logs);
        await _context.SaveChangesAsync();

        // Создаем тестовые изображения (имитация)
        var cameraImages = new List<CameraImage>
    {
        new CameraImage
        {
            ControllerId = controllers[0].Id,
            FileName = "img_1_20240101_120000.jpg",
            FilePath = "/images/img_1_20240101_120000.jpg",
            FileSize = 1024000
        },
        new CameraImage
        {
            ControllerId = controllers[1].Id,
            FileName = "img_2_20240101_120500.jpg",
            FilePath = "/images/img_2_20240101_120500.jpg",
            FileSize = 2048000
        },
        new CameraImage
        {
            ControllerId = controllers[2].Id,
            FileName = "img_3_20240101_121000.jpg",
            FilePath = "/images/img_3_20240101_121000.jpg",
            FileSize = 1536000
        }
    };

        _context.CameraImages.AddRange(cameraImages);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Полная очистка базы данных
    /// </summary>
    public async Task ClearDatabaseAsync()
    {
        try
        {
            // Удаляем все данные из таблиц в правильном порядке
            _context.CameraImages.RemoveRange(_context.CameraImages);
            _context.Logs.RemoveRange(_context.Logs);
            _context.SensorData.RemoveRange(_context.SensorData);
            _context.Controllers.RemoveRange(_context.Controllers);
            _context.Regions.RemoveRange(_context.Regions);

            await _context.SaveChangesAsync();
        }
        catch (Exception)
        {
            // Игнорируем ошибки, если таблицы не существуют
        }
    }

    /// <summary>
    /// Создание базы данных с тестовыми данными
    /// </summary>
    public async Task SetupDatabaseWithSeedDataAsync()
    {
        await CreateDatabaseAsync();
        await SeedDatabaseAsync();
    }
}