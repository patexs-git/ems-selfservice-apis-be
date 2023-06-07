using Newtonsoft.Json;

namespace Youxel.Dtos.UserManager.ProfileDto
{
    public class AddressDto
    {
        [JsonProperty("primaryAddressFlag")]
        public string PrimaryAddressFlag { get; set; }
        [JsonProperty("country")]
        public string Country { get; set; }
        [JsonProperty("addressStyle")]
        public string AddressStyle { get; set; }
        [JsonProperty("email")]
        public string Email { get; set; }
        [JsonProperty("area")]
        public string Area { get; set; }
        [JsonProperty("addressLine1")]
        public string AddressLine1 { get; set; }
        [JsonProperty("postalCode")]
        public string PostalCode { get; set; }
        [JsonProperty("additionalNumber")]
        public string AdditionalNumber { get; set; }
        [JsonProperty("street")]
        public string Street { get; set; }
        [JsonProperty("city")]
        public string City { get; set; }
        [JsonProperty("buildingNumber")]
        public string BuildingNumber { get; set; }

    }
}
