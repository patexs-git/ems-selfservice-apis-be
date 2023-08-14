using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.BpmCandidatesFillingVacancy
{
    public class BpmCandidatesFillingVacancyByEmpIdsReq
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        public List<BpmEmpIdsForCandidate> Candidates { get; set; }

    }
    public class BpmEmpIdsForCandidate
    {
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
     
    }

}
