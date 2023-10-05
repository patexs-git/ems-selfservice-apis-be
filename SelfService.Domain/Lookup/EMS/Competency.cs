using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.Lookup.EMS
{
    public class CompetencyDto //not applicable from SF side
    {
        public string Code { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string MaturityName { get; set; }
        public float Maturity { get; set; }
    }
    public class CompetencyRequest
    {
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("nameAr")]
        public string NameAr { get; set; }
        [JsonProperty("nameEn")]
        public string NameEn { get; set; }
    }
}
