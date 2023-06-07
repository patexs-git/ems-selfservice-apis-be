using Newtonsoft.Json;
using SelfService.Integration.Dto;
using System.Collections.Generic;
using System.Threading;
using static SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard.DashboardRolesResponse;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class GetDepartmentGroupFromKeyResponse : BpmCommonResponse
    {

        [JsonProperty("RolesNamesList")]
        public List<RoleNameList> RolesNamesList { get; set; }
    }

    public class RoleNameList
    {
        [JsonProperty("NameEn")]
        public string NameEn { get; set; }
        [JsonProperty("NameAr")]
        public string NameAr { get; set; }
        [JsonProperty("ServiceGroup")]
        public string ServiceGroup { get; set; }
    }
}
