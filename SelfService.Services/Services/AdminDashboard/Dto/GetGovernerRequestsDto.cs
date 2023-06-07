using Newtonsoft.Json;
using System.Collections.Generic;

namespace SelfService.Services.Services.AdminDashboard.Dto
{
    public class GetGovernerRequestsDto
    {
        [JsonProperty("govFilterReqsItems")]
        public List<GetGovernerDashboardRequestListDto> GovernerDashboardRequestLists { get; set; } = new List<GetGovernerDashboardRequestListDto>();
        [JsonProperty("govAllReqsCount")]
        public int AllRequestsCount { get; set; }
        [JsonProperty("govPendingReqsCount")]
        public int PendingRequestsCount { get; set; }
        [JsonProperty("govCompletedReqsCount")]
        public int CompeletedRequestsCount { get; set; }
        [JsonProperty("govRejectedReqsCount")]
        public int RejectedRequestsCount { get; set; }
    }
}
