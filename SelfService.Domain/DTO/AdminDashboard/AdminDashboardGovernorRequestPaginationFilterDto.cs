using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace SelfService.Domain.DTO.AdminDashboard
{
    public class AdminDashboardGovernorRequestPaginationFilterDto
    {
        [JsonProperty("requestType")]
        public string RequestType { get; set; }
        [JsonProperty("medRiskStsCode")]
        public string MedicalRiskStatusCode { get; set; }
        [JsonProperty("startDate")]
        public DateTime? StartDate { get; set; }
        [JsonProperty("endDate")]
        public DateTime? EndDate { get; set; }
        [JsonProperty("requester")]
        public List<string> Requesters { get; set; }
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonProperty("requestStatus")]
        public int? RequestStatus { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
    }
}
