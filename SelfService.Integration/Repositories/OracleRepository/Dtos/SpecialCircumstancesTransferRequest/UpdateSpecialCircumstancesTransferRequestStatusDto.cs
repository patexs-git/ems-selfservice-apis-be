using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest
{
    public class UpdateSpecialCircumstancesTransferRequestStatusDto
    {
        [JsonProperty("requestOrder")]

        public string RequestOrder { get; set; }
        [JsonProperty("statusId")]

        public int StatusId { get; set; }
    }
}
