using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.BpmCandidatesFillingVacancy
{
    public class BpmCandidatesFillingVacancyReq
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonProperty("requestStatusId")]
        public int? RequestStatusId { get; set; }
        [JsonProperty("Id")]
        public Guid? Id { get; set; }
        [JsonProperty("positionCode")]
        public string PositionCode { get; set; }
        [JsonProperty("requestDate")]
        public DateTime RequestDate { get; set; }
    }
}
