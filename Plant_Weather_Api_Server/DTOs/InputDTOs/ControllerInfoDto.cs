namespace PlantWeatherApiServer.DTOs.InputDTOs
{
    public class ControllerInfoDto
    {
        public string? Model { get; set; }
        public string? IPAddress { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public int RegionId { get; set; }
    }
}
