using Newtonsoft.Json;
using SelfService.Domain.DTO.UserDetails;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.InitiateRequest
{
    public class ProvisionServiceBody
    {
        //[JsonProperty("user")]
        //public User User { get; set; } = new User();

        [JsonProperty("user")]
        public UserERPDto User { get; set; }
        [JsonProperty("userAD")]
        public UserADDto  UserAd { get; set; }

        [JsonProperty("form")]
        public object Form { get; set; } = new Form();

        [JsonProperty("onBehalf")]
        public OnBehalf OnBehalf { get; set; } = new OnBehalf();
    }
}
