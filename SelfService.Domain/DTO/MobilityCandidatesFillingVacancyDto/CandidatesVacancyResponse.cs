using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.MobilityCandidatesFillingVacancyDto
{
    public class CandidatesVacancyResponse
    {
        [JsonProperty("candidateStatusCode")]
        public int? CandidateStatusCode { get; set; }
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }
        [JsonProperty("pagesCount")]
        public int PagesCount { get; set; }
        [JsonProperty("candidates")]
        public List<GetCandidatesVacancyResponse> Candidates { get; set; }

    }
}
