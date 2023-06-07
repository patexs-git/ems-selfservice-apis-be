using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.RoleMembers
{
    public class GetRoleMembersRootRequest
    {
        [JsonProperty("getRoleMembersRq")]
        public GetRoleMembersRq GetRoleMembersRq { get; set; }
    }
}
