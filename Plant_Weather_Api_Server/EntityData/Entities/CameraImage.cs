namespace PlantWeatherApiServer.EntityData.Entities
{
    public class CameraImage
    {
        public int Id { get; set; }

        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // Внешний ключ
        public int ControllerId { get; set; } // Информация о микроконтроллере

        // Навигационное свойство
        public ControllerInfo? Controller { get; set; }
    }
}
