using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.TerminateProcess
{
    public class TerminateProcessBody
    {
        [JsonProperty("processId")]
        public string ProcessId { get; set; }

        [JsonProperty("actionType")]
        public string ActionType { get; set; }
    }
}
