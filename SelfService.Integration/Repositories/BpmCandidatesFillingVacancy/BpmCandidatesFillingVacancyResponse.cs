using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.BpmCandidatesFillingVacancy
{
    public class BpmCandidatesFillingVacancyResponse
    {
        [JsonProperty("errorCode")]
        public string EerrorCode { get; set; }
        [JsonProperty("candidates")]
        public List<BpmCandidatesForFillingVacancy> Candidates { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }
    }
    public class BpmCandidatesForFillingVacancy
    {
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
        [JsonProperty("mobilityIndex")]
        public string MobilityIndex { get; set; }
        [JsonProperty("specialCaseScore")]
        public string SpecialCaseScore { get; set; }
    }
}
