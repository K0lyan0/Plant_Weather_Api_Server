namespace PlantWeatherApiServer.DTOs.OutputDTOs
{
    public class LogInfoResponse
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public string LogText { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public int ControllerId { get; set; }
        public string? ControllerModel { get; set; }
    }
}
