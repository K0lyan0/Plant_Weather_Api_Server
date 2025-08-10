namespace PlantWeatherApiServer.EntityData.Entities
{
    public class LogInfo
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty; // Статус лога
        public string LogText { get; set; } = string.Empty; // Текстовая часть лога
        public DateTime Timestamp { get; set; } = DateTime.UtcNow; // Дата получения лога

        // Внешний ключ
        public int ControllerId { get; set; }

        // Навигационное свойство
        public ControllerInfo? Controller { get; set; }
    }
}
