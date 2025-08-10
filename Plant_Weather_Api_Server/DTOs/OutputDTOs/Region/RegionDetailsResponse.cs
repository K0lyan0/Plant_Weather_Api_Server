namespace PlantWeatherApiServer.DTOs.OutputDTOs.Region
{
    public class RegionDetailsResponse
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<RegionControllerInfo> Controllers { get; set; } = new List<RegionControllerInfo>();
    }
}
