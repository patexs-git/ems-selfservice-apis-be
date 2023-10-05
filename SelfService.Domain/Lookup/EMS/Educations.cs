using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.Lookup.EMS
{
    // this become old agreement - new agreement with EducationAndExperience model
    public class Educations
    {
        [JsonProperty("educationCode")]
        public string EducationCode { get; set; }
        [JsonProperty("school")]
        public string School { get; set; }
        [JsonProperty("major")]
        public string Major { get; set; }
        [JsonProperty("degree")]
        public EducationDegrees Degree { get; set; }
        [JsonProperty("startDate")]
        public DateTime StartDate { get; set; }
        [JsonProperty("endDate")]
        public DateTime EndDate { get; set; }
    }
    public class EducationDegrees
    {
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("arLabel")]
        public string ArLabel { get; set; }
        [JsonProperty("enLabel")]
        public string EnLabel { get; set; }
    }
}
