namespace PlantWeatherApiServer.EntityData.Entities
{
    public class RegionInfo
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;

        // Навигационные свойства - список контроллеров в регионе
        public ICollection<ControllerInfo> Controllers { get; set; } = new List<ControllerInfo>();
    }
}
