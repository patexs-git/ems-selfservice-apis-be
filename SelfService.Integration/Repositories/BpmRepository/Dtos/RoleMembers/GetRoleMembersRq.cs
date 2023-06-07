using Newtonsoft.Json;
using SelfService.Integration.Dto;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.RoleMembers
{
    public class GetRoleMembersRq
    {
        [JsonProperty("header")]
        public BpmCommonHeader Header { get; set; }
    }
}
