using Newtonsoft.Json;


namespace SelfService.Integration.Repositories.BpmRepository.Dtos.CompleteTask
{
    public class CompleteTaskRootRequest
    {
        [JsonProperty("completeTaskRq")]
        public CompleteTaskRq CompleteTaskRq { get; set; }
    }
}
