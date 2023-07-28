using Newtonsoft.Json;
using SelfService.Domain.DTO;
using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class GetJobApplicationInterviewAndAssessmentResultDto
    {
        public Guid Id { get; set; }
        [JsonProperty("reqOrder")]
        public string RequestOrder { get; set; }
        [JsonProperty("isMatch")]
        public bool? IsMatch { get; set; }
        [JsonProperty("isAssessmentDone")]
        public bool? IsAssessmentDone { get; set; }
        [JsonProperty("assessmentResult")]
        public double? AssessmentResult { get; set; }
        [JsonProperty("assessmentAttachments")]
        public List<AttachmentDto> AssessmentAttachments { get; set; } = new List<AttachmentDto>();
        [JsonProperty("interviewResult")]
        public double? InterviewResult { get; set; }
        [JsonProperty("interviewQuestions")]
        public List<GetInterviewQuestionResultDto> InterviewQuestionsResults { get; set; }
    }

    public class GetInterviewQuestionResultDto
    {
        public int Number { get; set; }
        public string Question { get; set; }
        public double? Result { get; set; }
        public List<string> Notes { get; set; }
    }
}
