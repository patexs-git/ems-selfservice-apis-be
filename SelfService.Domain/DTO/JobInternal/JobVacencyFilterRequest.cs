using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.JobInternal
{
    public class JobVacencyFilterRequest
    {
        [JsonProperty("yearExperienceFrom")]
        public decimal? YearExperienceFrom { get; set; }
        [JsonProperty("yearExperienceTo")]
        public decimal? YearExperienceTo { get; set; }
        [JsonProperty("educationList")]
        public List<EdcationList> EducationList { get; set; }
        [JsonProperty("datePostfrom")]
        public DateTime? DatePostfrom { get; set; }
        [JsonProperty("datePostTo")]
        public DateTime? DatePostTo { get; set; }
        [JsonProperty("dateRelaseFrom")]
        public DateTime? DateRelaseFrom { get; set; }
        [JsonProperty("dateRelaseTo")]
        public DateTime? DateRelaseTo { get; set; }
        [JsonProperty("skip")]
        public int? Skip { get; set; }
        [JsonProperty("take")]
        public int? Take { get; set; }

        [JsonProperty("cake")]
        public bool Completed { get; set; }
       [JsonIgnore]
        public string UserEmail { get; set; }



    }

    public class EdcationList
    {
        [JsonProperty("id")]
        public int? Id { get; set; }

        [JsonProperty("nameAr")]
        public string NameAr { get; set; }

        [JsonProperty("nameEn")]
        public string NameEn { get; set; }
    }
}
