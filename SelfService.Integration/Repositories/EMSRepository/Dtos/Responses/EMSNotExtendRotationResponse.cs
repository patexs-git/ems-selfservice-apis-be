using Newtonsoft.Json;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EMSNotExtendRotationResponse
    {
        [JsonProperty("sendNotificationNewRs")]
        public SendNotificationNewRs sendNotificationNewRs { get; set; }
    }
    public class SendNotificationNewRs
    {
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("success")]
        public string Success { get; set; }
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
        [JsonProperty("result")]
        public Result Result { get; set; }
        [JsonProperty("isActive")]
        public string IsActive { get; set; }
    }
    public class Result
    {
        [JsonProperty("header")]
        public string Header { get; set; }
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonProperty("status")]
        public Status Status { get; set; }
    }
    public class StatusO
    {
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("description")]
        public string description { get; set; }  
    }
}
