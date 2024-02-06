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
        [JsonProperty("interviewDetails")]
        public InterviewDetails InterviewDetails { get; set; }
    }

    public class InterviewDetails
    {
        [JsonProperty("questionResults")]
        public List<GetInterviewQuestionResultDto> QuestionResults { get; set; }
        [JsonProperty("comments")]
        public List<InterviewComment> Comments { get; set; }
    }

    public class GetInterviewQuestionResultDto
    {
        public int Number { get; set; }
        public string Question { get; set; }
        public double? Result { get; set; }
        public List<QuestionNote> Notes { get; set; }
    }

    public class QuestionNote : Interviewer
    {
        public string Note { get; set; }
    }

    public class InterviewComment : Interviewer
    {
        public string Comment { get; set; }
    }

    public class Interviewer
    {
        public string UserId { get; set; }
        public string UserNameEn { get; set; }
        public string UserNameAr { get; set; }
    }

    internal class InterviewQuestionResultDetails : Interviewer
    {
        public int Number { get; set; }
        public double Points { get; set; }
        public bool IsTechnical { get; set; }
        public string Question { get; set; }
        public string Note { get; set; }
        public double Rate { get; set; }
    }
}
