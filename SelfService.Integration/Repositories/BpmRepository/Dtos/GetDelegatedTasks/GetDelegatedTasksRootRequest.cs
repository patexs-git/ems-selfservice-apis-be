using Newtonsoft.Json;
using SelfService.Integration.Repositories.BpmRepository.Dtos.DelegateTask;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetDelegatedTasks
{
    public class GetDelegatedTasksRootRequest
    {
        [JsonProperty("getDelegatedTasksRq")]
        public GetDelegatedTasksRq GetDelegatedTasksRq { get; set; }
    }
}