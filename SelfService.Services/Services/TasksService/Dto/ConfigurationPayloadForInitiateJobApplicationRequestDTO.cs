using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class ConfigurationPayloadForInitiateJobApplicationRequestDTO
    {
        [JsonProperty("departmentThreshold")]
        public float DepartmentThreshold { get; set; }
        [JsonProperty("scoringEngine")]
        public object ScoringEngine { get; set; }
        [JsonProperty("tieBreak")]
        public object TieBreak { get; set; }

        [JsonProperty("interviewPercentage")]
        public float InterviewPercentage { get; set; }
        [JsonProperty("assessmentPercentage")]
        public float AssessmentPercentage { get; set; }

    }

}
