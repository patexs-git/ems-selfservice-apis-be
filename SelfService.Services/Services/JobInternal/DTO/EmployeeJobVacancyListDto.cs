using Newtonsoft.Json;
using SelfService.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.JobInternal.DTO
{
    public class EmployeeJobVacancyListDto
    {
        [JsonProperty("id")]
        public Guid id { get; set; }
        [JsonProperty("codVac")]
        public string Code { get; set; }

        [JsonProperty("sctrAr")]
        public string sectorAr { get; set; }

        [JsonProperty("sctrEn")]
        public string sectorEn { get; set; }

        [JsonProperty("jobTitlAr")]
        public string jobTitleAr { get; set; }

        [JsonProperty("jobTitlEn")]
        public string jobTitleEn { get; set; }

        [JsonProperty("jobfmlyAr")]
        public string DepartmentAR { get; set; }

        [JsonProperty("jobfmlyEn")]
        public string DepartmentEN { get; set; }

        [JsonProperty("exprnc")]
        public decimal Yearsofexperience { get; set; }

        [JsonProperty("crtionDt")]
        public DateTime dateRelase { get; set; }

        [JsonProperty("mtchSts")]
        public bool? matchStatus { get; set; }
 
        [JsonProperty("vcncySts")]
        public string RequestStatus { get; set; }
        [JsonProperty("stsCode")]
        public string StatusCode { get; set; }
    }
}
