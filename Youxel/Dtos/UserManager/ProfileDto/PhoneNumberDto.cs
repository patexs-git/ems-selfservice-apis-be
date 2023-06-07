
using Newtonsoft.Json;

namespace Youxel.Dtos.UserManager.ProfileDto
{
    public class PhoneNumberDto
    {
        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }
        [JsonProperty("phoneType")]
        public string PhoneType { get; set; }
    }
}
