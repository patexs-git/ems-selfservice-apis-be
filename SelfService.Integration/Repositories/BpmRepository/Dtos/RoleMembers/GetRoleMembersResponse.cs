using Newtonsoft.Json;
using SelfService.Integration.Dto;
using System.Collections.Generic;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.RoleMembers
{
    public class GetRoleMembersResponse : BpmCommonResponse
    {
        [JsonProperty("roleMembers")]
        public List<string> RoleMembers { get; set; } = new List<string>();
    }
}
