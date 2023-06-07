using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.ParamAppliedDuringSmartMatchJobConfigService.Dto
{
    public class EditParamAppliedDuringSmartMatchJobConfigDto : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get; set; }
        [JsonProperty("jobFamily")]
        public bool JobFamily { get; set; }
        [JsonProperty("yearsOfExperience")]
        public bool YearsOfExperience { get; set; }
        [JsonProperty("education")]
        public bool Education { get; set; }
        [JsonProperty("competency")]
        public bool Competency { get; set; }
        [JsonProperty("competencyMatchPercentage")]
        public float CompetencyMatchPercentage { get; set; }
        [JsonProperty("numOfCompetencyForMatching")]
        public int NumOfCompetencyForMatching { get; set; }
        [JsonIgnore]
        public bool IsDeleted { get; set; } = false;
        [JsonIgnore]
        public string ModifiedByName { get; set; }
        [JsonIgnore]
        public string CreatedByName { get; set; }
        [JsonIgnore]
        public DateTime? CreatedDate { get; set; }=DateTime.Now;
        [JsonIgnore]
        public string CreatedById { get; set; }
        [JsonIgnore]
        public DateTime? ModifiedDate { get; set; } 
        [JsonIgnore]
        public string ModifiedById { get; set; }
    }
}
