using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class LocationInfoResponse
    {
        [JsonProperty("locationInfo")]
        public LocationInfo LocationInfo { get; set; }
    }
    public class LocationInfo
    {
        [JsonProperty("class")]
        public string ClassEn { get; set; }
        [JsonProperty("class_AR")]
        public string ClassAr { get; set; }
        [JsonProperty("location")]
        public string LocationEn { get; set; }
        [JsonProperty("location_AR")]
        public string LocationAr { get; set; }
        [JsonProperty("province")]
        public string ProvinceEn { get; set; }
        [JsonProperty("province_AR")]
        public string ProvinceAr { get; set; }
        [JsonProperty("region")]
        public string RegionEn { get; set; }
        [JsonProperty("region_AR")]
        public string RegionAr { get; set; }
    }
}
