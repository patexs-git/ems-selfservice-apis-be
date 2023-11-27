using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest
{
    public class ExecuteTaskRequest
    {
        [JsonProperty("requstOrder")]
        public string RequstOrder { get; set; }
        [JsonProperty("comment")]
        public string Comment { get; set; }
        [JsonProperty("requestPendingOnId")]
        public Guid RequestPendingOnId { get; set; }
        [JsonProperty("takenActionId")]
        public Guid TakenActionId { get; set; }
        [JsonProperty("completionDate")]
        public DateTime CompletionDate { get; set; }
        [JsonProperty("bpmTaskId")]
        public string BpmTaskId { get; set; }
        [JsonProperty("bpmProcessId")]
        public Guid BpmProcessId { get; set; }
        [JsonProperty("taskSubmittedRowDataJson")]
        public string TaskSubmittedRowDataJson { get; set; }
        [JsonProperty("isOwner")]
        public bool? IsOwner { get; set; }
    }
}
