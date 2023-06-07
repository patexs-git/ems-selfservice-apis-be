using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Body
{
    public class RejectJobApplicationBody
    {
        [JsonProperty("applicationRequestId")]
        public string ApplicationRequestOrder { get; set; }
        [JsonProperty("reasonForRejection")]
        public string RejectionReason { get; set; }
        [JsonProperty("vacancyRequestId")]
        public string VacancyRequestOrder { get; set; }
    }
}
