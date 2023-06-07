using Newtonsoft.Json;
using SelfService.Integration.Dto;
using System.Collections.Generic;
using System.Threading;
using static SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.DashboardRolesResponse;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class DashboardRolesResponse : BpmCommonResponse
    {

        [JsonProperty("approvalGroups")]
        public List<string> approvalGroups { get; set; }
    }
}
