using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetDelegatedTasks
{
    public class GetDelegatedTasksResponseRoot
    {
        [JsonProperty("getDelegatedTasksRq")]
        public GetDelegatedTasksRq GetDelegatedTasksRq { get; set; }
        [JsonProperty("getDelegatedTasksRs")]
        public GetDelegatedTasksRs GetDelegatedTasksRs { get; set; }
    }
}