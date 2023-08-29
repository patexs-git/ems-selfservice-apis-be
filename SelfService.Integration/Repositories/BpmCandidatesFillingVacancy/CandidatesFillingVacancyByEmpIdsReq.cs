using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.BpmCandidatesFillingVacancy
{
    public class CandidatesFillingVacancyByEmpIdsReq
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonProperty("file")]
        public IFormFile File { get; set; }
    }
}
