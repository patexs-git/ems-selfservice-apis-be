using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using SelfService.Domain.Enum;
using SelfService.Services.Services.EMS.Dto;

namespace SelfService.Domain.DTO.JobInternal
{
    public class EmployeeJobVacencyFilterRequest
    {
        [JsonProperty("yearExpFrom")]
        public int? YearexperienceFrom { get; set; }

        [JsonProperty("yearExpTo")]
        public int? YearexperienceTo { get; set; }

        [JsonProperty("educLst")]
        public List<EdcationList> EducationList { get; set; }

        [JsonProperty("jobTitlLst")]
        public List<JobTitleDto> JobTitleList { get; set; }

        [JsonProperty("myApp")]
        public bool MyApplication { get; set; }

        [JsonProperty("creationFromDate")]
        public DateTime? DateRelaseFrom { get; set; }

        [JsonProperty("creationToDate")]
        public DateTime? DateRelaseTo { get; set; }

        [JsonProperty("mtchSts")]
        public bool? MatchStatus { get; set; }=true;
        public int? Skip { get; set; }
        public int? Take { get; set; }
    }

}
