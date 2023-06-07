using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.JobInternal.DTO
{
    public class PublishJobInternalDto
    {
        [JsonProperty("start_Data_Posting")]
        public string StartDatePosting { get; set; }
        [JsonProperty("end_Data_Posting")]
        public string EndDatePosting { get; set; }
        [JsonProperty("assessments")]
        public bool Assessment { get; set; }
        [JsonProperty("interview")]
        public bool Interview { get; set; }
        [JsonProperty("interview_Panel")]
        public List<InterviewPanelDate> InterviewPanel { get; set; }
        [JsonProperty("recruiter")]
        public string Recruiter { get; set; }
    }
    public class InterviewPanelDate
    {
        public string mail { get; set; }
    }
}
