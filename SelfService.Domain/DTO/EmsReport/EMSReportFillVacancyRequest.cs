using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmsReport
{
    public class EMSReportFillVacancyRequest
    {
        [JsonProperty("dateFrom")]
        public DateTime? DateFrom { get; set; }
        [JsonProperty("dateTo")]
        public DateTime? DateTo { get; set; }
        [JsonProperty("employeeEmail")]
        public string EmployeeEmail { get; set; }
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonProperty("status")]
        public List<int?> Status { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}
