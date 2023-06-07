using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace SelfService.Integration.Dto
{
    public class BpmCommonHeader
    {
        public BpmCommonHeader( string businessServiceName, string senderId="",string isResubmit="false", string channelId="DEV", string language="ENGLISH",string subProcess="",List<AdditionalInfo> additionalInfo = null,string messageId =null, string requestId = null)
        {
            MessageId = messageId ?? Guid.NewGuid().ToString();
            BusinessService = businessServiceName;
            SenderId = senderId;
            ChannelId = channelId;
            SubProcess = subProcess;
            IsResubmit = isResubmit;
            Language = language;
            AdditionalInfo = additionalInfo ?? new List<AdditionalInfo>();
            RequestId = requestId;
        }

        [JsonProperty("messageId")]
        public string MessageId { get; set; }

        [JsonProperty("businessService")]
        public string BusinessService { get; set; }

        [JsonProperty("channelId")]
        public string ChannelId { get; set; }

        [JsonProperty("senderId")]
        public string SenderId { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; } = DateTime.UtcNow.ToString();

        [JsonProperty("subProcess")]
        public string SubProcess { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("isResubmit")]
        public String IsResubmit { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("additionalInfo")]
        public List<AdditionalInfo> AdditionalInfo { get; set; }
    }

    public class AdditionalInfo
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
