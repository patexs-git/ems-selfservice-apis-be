using Newtonsoft.Json;
using System;

namespace SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest
{
    public class UpdateSpecialCircumstancesTransferRequestDto
    {
        [JsonProperty("requstOrder")]
        public string RequstOrder { get; set; }
        [JsonProperty("statusId")]
        public int StatusId { get; set; }
        [JsonProperty("requestPendingOnId")]
        public Guid RequestPendingOnId { get; set; }
    }
}
