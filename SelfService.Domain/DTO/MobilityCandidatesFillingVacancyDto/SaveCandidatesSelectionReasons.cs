using Newtonsoft.Json;
using System.Collections.Generic;

namespace SelfService.Domain.DTO.MobilityCandidatesFillingVacancyDto
{
    public class SaveCandidatesSelectionReasons
    {
        [JsonRequired]
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("unselected_candidates")]
        public List<CandidatesSelectionReason> Candidates { get; set; }
        
        [JsonProperty("selected_candidate")]
        public string SelectedCandidate { get; set; }

    }
    public class CandidatesSelectionReason
    {

        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

    }
}
