using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.JobInternal.DTO
{
    public class JobVacancyListDto
    {
        [JsonProperty("title")]
        public string Title { get; set; }
        [JsonProperty("id")]
        public Guid Id { get; set; }
        [JsonProperty("codVac")]
        public string Code { get; set; }
        [JsonProperty("experience")]
        public decimal TotalYearsOfExperience { get; set; }
        [JsonProperty("educationAr")]
        public string EducationNameAr { get; set; }

        [JsonProperty("educationEn")]
        public string EducationNameEn { get; set; }

        [JsonProperty("datePost")]
        public DateTime StartDatePosting { get; set; }
        [JsonProperty("dateRelase")]
        public DateTime CreatedDate { get; set; }

        [JsonProperty("statusAr")]
        public string statusAr { get; set; }


        [JsonProperty("statusEn")]
        public string statusEn { get; set; }

        [JsonProperty("statusCode")]
        public string statusCode { get; set; }


    }
}
