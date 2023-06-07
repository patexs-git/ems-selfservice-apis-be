using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.TerminateProcess
{
    public class TerminateProcessRootRequest
    {
        [JsonProperty("terminateProcessRq")]
        public TerminateProcessRq TerminateProcessRq { get; set; }
    }
}
