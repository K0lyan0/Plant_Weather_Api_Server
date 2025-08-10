namespace PlantWeatherApiServer.EntityData.Entities
{
    public class SensorData
    {
        public int Id { get; set; }
        public double? Temperature { get; set; }
        public double? HumidityAir { get; set; }
        public double? HumiditySoil { get; set; }
        public double? Pressure { get; set; }
        public double? Illuminance { get; set; } // Освещенность
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // Внешний ключ
        public int ControllerId { get; set; }

        // Навигационное свойство
        public ControllerInfo? Controller { get; set; }


    }
}
