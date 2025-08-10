namespace PlantWeatherApiServer.DTOs.OutputDTOs.Controller
{
    public class ControllerSensorData
    {
        public double? Temperature { get; set; }
        public double? HumidityAir { get; set; }
        public double? HumiditySoil { get; set; }
        public double? Pressure { get; set; }
        public double? Illuminance { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
