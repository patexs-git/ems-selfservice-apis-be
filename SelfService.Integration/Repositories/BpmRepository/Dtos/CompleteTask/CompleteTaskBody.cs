using Newtonsoft.Json;
using SelfService.Integration.Repositories.BpmRepository.Dtos.InitiateRequest;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.CompleteTask
{
    public class CompleteTaskBody
    {
        [JsonProperty("taskId")]
        public string TaskId { get; set; }

        [JsonProperty("processId")]
        public string ProcessId { get; set; }

        [JsonProperty("actionType")]
        public string ActionType { get; set; } //Complete / Cancel
        
        [JsonProperty("assignTo")]
        public string AssignTo { get; set; } //approverName

        [JsonProperty("completedBy")]
        public string CompletedBy { get; set; } //approverName
       
        [JsonProperty("userAction")]
        public string UserAction { get; set; } //Approve/Reject ( taken action )

        [JsonProperty("userComment")]
        public string UserComment { get; set; }

        [JsonProperty("additionalForm")]
        public object AdditionalForm { get; set; } = new Form();
        [JsonProperty("nextApproval")]
        public string NextApproval { get; set; }

        [JsonProperty("payload")]
        public string payload { get; set; }
    } 
}
