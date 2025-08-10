namespace PlantWeatherApiServer.DTOs.OutputDTOs.SensorFilterByDate
{
    public class SensorDataFilterResponse
    {
        public int ControllerId { get; set; }
        public string? ControllerModel { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<SensorDatePoint> DatePoints { get; set; } = new List<SensorDatePoint>();
        public int TotalCount { get; set; }
    }
}
