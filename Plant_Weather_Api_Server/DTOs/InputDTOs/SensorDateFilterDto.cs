namespace PlantWeatherApiServer.DTOs.InputDTOs
{
    public class SensorDateFilterDto
    {
        public int ControllerId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
