using Newtonsoft.Json;
using SelfService.Integration.Dto;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class DashboardUserBody
    {
        [JsonProperty("userID")]
        public string userID { get; set; }
    }
}
