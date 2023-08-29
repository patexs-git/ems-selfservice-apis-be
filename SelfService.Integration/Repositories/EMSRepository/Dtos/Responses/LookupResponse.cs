using Newtonsoft.Json;
using System.Collections.Generic;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class Lookup
    {
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("name")]
        public string NameEn { get; set; }
        [JsonProperty("name_AR")]
        public string NameAr { get; set; }
        [JsonProperty("costCenterId")]
        public string CostCenterId { get; set; }
    }
    public class LocationLookupResponse
    {
        [JsonProperty("locations")]
        public List<Lookup> Lookup { get; set; }
    }
    public class LegalEntityLookupResponse
    {
        [JsonProperty("legal-entities")]
        public List<Lookup> Lookup { get; set; }
    }
    public class SectorLookupResponse
    {
        [JsonProperty("businessUnits")]
        public List<Lookup> Lookup { get; set; }
    }
    public class GeneralDepartmenetLookupResponse
    {
        [JsonProperty("divisions")]
        public List<Lookup> Lookup { get; set; }
    }
    public class DepartmenetLookupResponse
    {
        [JsonProperty("departments")]
        public List<Lookup> Lookup { get; set; }
    }
    public class DivisionLookupResponse
    {
        [JsonProperty("sections")]
        public List<Lookup> Lookup { get; set; }
    }
    public class SectionLookupResponse
    {
        [JsonProperty("level5s")]
        public List<Lookup> Lookup { get; set; }
    }
    public class UnitLookupResponse
    {
        [JsonProperty("level6s")]
        public List<Lookup> Lookup { get; set; }
    }
    public class RoleMemberLookupResponse
    {
        [JsonProperty("roleMembers")]
        public List<string> Lookup { get; set; }
    }
    public class GradeLookupResponse
    {
        [JsonProperty("grades")]
        public List<string> Lookup { get; set; }
    }
   
}
