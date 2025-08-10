namespace PlantWeatherApiServer.EntityData.Entities
{
    public class ControllerInfo
    {
        public int Id { get; set; }
        public string? Model { get; set; }
        public string? IPAddress { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }

        // Внешний ключ для связи с регионом
        public int RegionId { get; set; }

        // Навигационные свойства
        public ICollection<SensorData> SensorData { get; set; } = new List<SensorData>();
        public ICollection<LogInfo> Logs { get; set; } = new List<LogInfo>();
        public ICollection<CameraImage> CameraImages { get; set; } = new List<CameraImage>();

        // Навигационное свойство для региона
        public RegionInfo? Region { get; set; }
    }
}
