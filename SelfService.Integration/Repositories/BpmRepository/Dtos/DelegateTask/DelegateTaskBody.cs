using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.DelegateTask
{
    public class DelegateTaskBody
    {
        [JsonProperty("taskId")] public string TaskId { get; set; }

        [JsonProperty("requestId")] public string RequestId { get; set; }

        [JsonProperty("processId")] public string ProcessId { get; set; }

        [JsonProperty("requestType")] public string RequestType { get; set; } //Delegate / Assign

        [JsonProperty("assignTo")] public string AssignTo { get; set; }

        [JsonProperty("actionType")] public string ActionType { get; set; }

        [JsonProperty("assignToNameEn")] public string AssignToNameEn { get; set; }

        [JsonProperty("assignToNameAr")] public string AssignToNameAr { get; set; }

        [JsonProperty("assignFrom")] public string AssignFrom { get; set; }

        [JsonProperty("assignFromNameEn")] public string AssignFromNameEn { get; set; }

        [JsonProperty("assignFromNameAr")] public string AssignFromNameAr { get; set; }
    }
}