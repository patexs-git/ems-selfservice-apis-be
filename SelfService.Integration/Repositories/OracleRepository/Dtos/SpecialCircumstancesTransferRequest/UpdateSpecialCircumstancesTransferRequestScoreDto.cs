using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest
{
    public class UpdateScoreForSpecialCircumstancesTransferRequestDto
    {
        [JsonProperty("requestOrder")]
        public string RequestOrder { get; set; }
        [JsonProperty("score")]
        public string Score { get; set; }
    }
}
