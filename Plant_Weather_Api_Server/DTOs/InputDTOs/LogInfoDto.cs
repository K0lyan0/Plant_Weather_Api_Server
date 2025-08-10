namespace PlantWeatherApiServer.DTOs.InputDTOs
{
    public class LogInfoDto
    {
        public string Status { get; set; } = string.Empty;
        public string LogText { get; set; } = string.Empty;
        public int ControllerId { get; set; }
    }
}
