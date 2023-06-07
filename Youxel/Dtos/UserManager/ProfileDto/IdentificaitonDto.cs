using Newtonsoft.Json;

namespace Youxel.Dtos.UserManager.ProfileDto
{
    public class IdentificaitonDto
    {
        [JsonProperty("identificationNumber")]
        public string IdentificationNumber { get; set; }
        [JsonProperty("identificationType")]
        public string IdentificationType { get; set; }
    }
}
