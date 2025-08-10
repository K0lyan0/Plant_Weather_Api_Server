namespace PlantWeatherApiServer.DTOs.OutputDTOs
{
    public class CameraImageResponse
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime Timestamp { get; set; }
        public int ControllerId { get; set; }
        public string? ControllerModel { get; set; }
    }
}
