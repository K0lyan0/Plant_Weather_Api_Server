namespace PlantWeatherApiServer.DTOs.InputDTOs
{
    public class SensorDataDto
    {
        public int ControllerId { get; set; }
        public double? Temperature { get; set; }
        public double? HumidityAir { get; set; }
        public double? HumiditySoil { get; set; }
        public double? Pressure { get; set; }
        public double? Illuminance { get; set; } // Освещенность
    }
}
