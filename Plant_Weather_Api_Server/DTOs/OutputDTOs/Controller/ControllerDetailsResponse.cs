namespace PlantWeatherApiServer.DTOs.OutputDTOs.Controller
{
    public class ControllerDetailsResponse
    {
        public int Id { get; set; }
        public string? Model { get; set; }
        public string? IPAddress { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public int RegionId { get; set; }
        public string RegionDescription { get; set; } = string.Empty;
        public List<ControllerSensorData> RecentSensorData { get; set; } = new List<ControllerSensorData>();
    }
}
