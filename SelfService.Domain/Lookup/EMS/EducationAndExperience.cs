using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.Lookup.EMS
{
    public class EducationAndExperience
    {
        [JsonProperty("education")]
        public EducationInfo EducationInfo { get; set; }
        [JsonProperty("experience")]
        public decimal YearsOfExperience { get; set; }
    }
    public class EducationInfo
    {
        [JsonProperty("eduNameAr")]
        public string EducationNameAr { get; set; }
        [JsonProperty("eduNameEn")]
        public string EducationNameEn { get; set; }
        [JsonProperty("eduNameCode")]
        public string EducationCode { get; set; }
    }
}
