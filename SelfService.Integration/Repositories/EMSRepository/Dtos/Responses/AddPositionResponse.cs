using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class AddPositionResponse
    {
        [JsonProperty("result")]
        public AddPositionResult Result { get; set; }
        [JsonProperty("status")]
        public Status Status { get; set; }
    }
    public class AddPositionResult
    {
        [JsonProperty("positionCode")]
        public string positionCode { get; set; }
    }
}
