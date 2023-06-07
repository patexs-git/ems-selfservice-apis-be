using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class DashboardRequestsBody
    {
        [JsonProperty("users")]
        public string users { get; set; }
        [JsonProperty("fromDate")]
        public string fromDate { get; set; }
        [JsonProperty("toDate")]
        public string toDate { get; set; }
    }
}
