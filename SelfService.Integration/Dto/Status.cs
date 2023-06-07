using Newtonsoft.Json;

namespace SelfService.Integration.Dto
{
    public class StatusDoc
    {
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }
            
    }
}
