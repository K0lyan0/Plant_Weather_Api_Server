namespace PlantWeatherApiServer.DTOs.InputDTOs
{
    public class CameraImageUploadDto
    {
        public int ControllerId { get; set; }
        public IFormFile Image { get; set; } = null!;
    }
}
