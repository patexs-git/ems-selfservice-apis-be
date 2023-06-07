using Newtonsoft.Json;
using System;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class DashboardRolesRequest
    {
        [JsonProperty("GUID")]
        public Guid GUID { get; set; }
    }
}
