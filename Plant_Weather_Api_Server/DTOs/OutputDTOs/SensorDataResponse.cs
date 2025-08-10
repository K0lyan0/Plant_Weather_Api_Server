namespace PlantWeatherApiServer.DTOs.OutputDTOs
{
    public class SensorDataResponse
    {
        public int Id { get; set; }
        public double? Temperature { get; set; }
        public double? HumidityAir { get; set; }
        public double? HumiditySoil { get; set; }
        public double? Pressure { get; set; }
        public double? Illuminance { get; set; }
        public DateTime Timestamp { get; set; }
        public int ControllerId { get; set; }
    }
}
