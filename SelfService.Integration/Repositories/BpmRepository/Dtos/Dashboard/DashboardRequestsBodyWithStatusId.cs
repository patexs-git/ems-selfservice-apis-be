using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class DashboardRequestsBodyWithStatusId : DashboardRequestsBody
    {
        [JsonProperty("statusIDs")]
        public string statusIds { get; set; }

    }
}
