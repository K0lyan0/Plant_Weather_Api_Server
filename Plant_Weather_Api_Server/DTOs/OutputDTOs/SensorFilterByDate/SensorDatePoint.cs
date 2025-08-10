namespace PlantWeatherApiServer.DTOs.OutputDTOs.SensorFilterByDate
{
    public class SensorDatePoint
    {
        public int Id { get; set; }
        public double? Temperature { get; set; }
        public double? HumidityAir { get; set; }
        public double? HumiditySoil { get; set; }
        public double? Pressure { get; set; }
        public double? Illuminance { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
