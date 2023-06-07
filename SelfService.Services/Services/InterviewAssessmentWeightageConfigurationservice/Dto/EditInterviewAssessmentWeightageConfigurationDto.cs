using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.InterviewAssessmentWeightageConfigurationservice.Dto
{
    public class EditInterviewAssessmentWeightageConfigurationDto : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get; set; }

        [JsonProperty("personalInterview")]
        public float PersonalInterviews { get; set; }

        [JsonProperty("evalTechAndBehavioral")]
        public float EvaluationsTechnicalAndBehavioral { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; } = false;

        [JsonIgnore]
        public string ModifiedByName { get; set; }

        [JsonIgnore]
        public string CreatedByName { get; set; }

        [JsonIgnore]
        public DateTime? CreatedDate { get; set; } = DateTime.Now;

        [JsonIgnore]
        public string CreatedById { get; set; }

        [JsonIgnore]
        public DateTime? ModifiedDate { get; set; }  

        [JsonIgnore]
        public string ModifiedById { get; set; }
    }
}
