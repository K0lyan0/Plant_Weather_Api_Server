namespace PlantWeatherApiServer.DTOs.OutputDTOs.Region
{
    public class RegionControllerInfo
    {
        public int Id { get; set; }
        public string? Model { get; set; }
        public string? IPAddress { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public DateTime LastDataTimestamp { get; set; } // Время последних данных
    }
}
