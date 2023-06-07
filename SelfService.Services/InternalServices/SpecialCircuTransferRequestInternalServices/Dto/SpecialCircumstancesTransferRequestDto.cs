using Newtonsoft.Json;

namespace SelfService.Services.InternalServices.SpecialCircuTransferRequestInternalServices.Dto
{
    public class SpecialCircumstancesTransferRequestDto
    {
        [JsonProperty("newSector")]
        public PropertyDetails Sector { get; set; }
        [JsonProperty("newGeneralDepartment")]
        public PropertyDetails GeneralDepartment { get; set; }
        [JsonProperty("newDepartment")]
        public PropertyDetails Department { get; set; }
        [JsonProperty("newDivision")]
        public PropertyDetails Division { get; set; }
    }
    public class PropertyDetails
    {
        [JsonProperty("key")]
        public string Id { get; set; }
        [JsonProperty("text")]
        public string Name { get; set; }
    }
}
