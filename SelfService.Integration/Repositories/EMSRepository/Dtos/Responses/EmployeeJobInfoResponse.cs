using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EmployeeJobInfoResponse
    {
        [JsonProperty("empInfo")]
        public EmployeeInfo EmployeeInfo { get;set; }
        [JsonProperty("vacaJobInfo")]
        public VacancyJobInfo VacancyJobInfo { get;set; }
        [JsonProperty("latestEmpRating")]
        public EmployeeLatestRatingResponse LatestEmployeeRating { get;set; }
        [JsonProperty("secondLastRating")]
        public EmployeeSecondLatestRatingResponse SecondLastRating { get;set; }
    }
}
