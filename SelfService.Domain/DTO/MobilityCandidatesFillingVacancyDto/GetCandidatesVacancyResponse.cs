using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace SelfService.Domain.DTO.MobilityCandidatesFillingVacancyDto
{
    public class GetCandidatesVacancyResponse
    {
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
        [JsonIgnore]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("employeeAr")]
        public string EmployeeAr {
            get
            {
                return EmployeeId + " - " +  EmployeeNameAr;
            }
        }
        [JsonIgnore]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("employeeEn")]
        public string EmployeeEn
        {
            get
            {
                return EmployeeId + " - " + EmployeeNameEn;
            }
        }
        [JsonIgnore]
        public string JobCode { get; set; }
        [JsonIgnore]
        public string JobTitleEN { get; set; }
        [JsonIgnore]
        public string JobTitleAR { get; set; }
        [JsonProperty("jobTitlEn")]
        public string JobTitleEn
        {
            get
            {
                return JobCode + " - " + JobTitleEN;
            }
        }
        [JsonProperty("jobTitlAr")]
        public string JobTitleAr
        {
            get
            {
                return JobCode + " - " + JobTitleAR;
            }
        }
        [JsonProperty("sectorAr")]
        public string SectorEN { get; set; }
        [JsonProperty("sectorEn")]
        public string SectorAR { get; set; }
        [JsonProperty("locationAr")]
        public string LocationAR { get; set; }
        [JsonProperty("locationEn")]
        public string LocationEN { get; set; }
        [JsonProperty("totaleScore")]
        public decimal TotaleScore { get; set; }
        [JsonProperty("mobilityIndex")]
        public decimal MobilityIndex { get; set; }
        [JsonProperty("specialCaseScore")]
        public decimal SpecialCaseScore { get; set; }
        [JsonProperty("rank")]
        public int? Rank { get; set; }
    }
}
