using PlantWeatherApiServer.EntityData.Entities;
using Microsoft.EntityFrameworkCore;

namespace PlantWeatherApiServer.EntityData;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<ControllerInfo> Controllers { get; set; }
    public DbSet<SensorData> SensorData { get; set; }
    public DbSet<LogInfo> Logs { get; set; }
    public DbSet<CameraImage> CameraImages { get; set; }
    public DbSet<RegionInfo> Regions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ControllerInfo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Model).IsRequired(false).HasMaxLength(100);
            entity.Property(e => e.IPAddress).IsRequired(false).HasMaxLength(45);
            entity.Property(e => e.Longitude).IsRequired();
            entity.Property(e => e.Latitude).IsRequired();
            entity.Property(e => e.RegionId).IsRequired();

            // Настройка связи с регионом
            entity.HasOne(d => d.Region)
                .WithMany(p => p.Controllers)
                .HasForeignKey(d => d.RegionId)
                .OnDelete(DeleteBehavior.SetNull); // При удалении региона RegionId станет NULL
        });

        modelBuilder.Entity<SensorData>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Temperature).IsRequired(false);
            entity.Property(e => e.HumidityAir).IsRequired(false);
            entity.Property(e => e.HumiditySoil).IsRequired(false);
            entity.Property(e => e.Pressure).IsRequired(false);
            entity.Property(e => e.Illuminance).IsRequired(false);
            entity.HasOne(d => d.Controller)
                .WithMany(p => p.SensorData)
                .HasForeignKey(d => d.ControllerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LogInfo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.Property(e => e.LogText).IsRequired();
            entity.HasOne(d => d.Controller)
                .WithMany(p => p.Logs)
                .HasForeignKey(d => d.ControllerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CameraImage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ControllerId).IsRequired();
            entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FilePath).IsRequired().HasMaxLength(500);
            entity.Property(e => e.FileSize).IsRequired();
            entity.HasOne(d => d.Controller)
                .WithMany(p => p.CameraImages)
                .HasForeignKey(d => d.ControllerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RegionInfo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(500);

        });

        base.OnModelCreating(modelBuilder);
    }
}

