using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.MobilityCandidatesFillingVacancyDto
{
    public class GetCandidateDetialsReq
    {
        [JsonRequired]
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonRequired]
        [JsonProperty("empCode")]
        public string EmployeeId { get; set; }

    }
}
