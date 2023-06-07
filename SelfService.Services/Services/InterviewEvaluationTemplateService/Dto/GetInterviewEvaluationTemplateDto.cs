using Newtonsoft.Json;
using System.Collections.Generic;

namespace SelfService.Services.Services.InterviewEvaluationTemplateService.Dto
{
    public class GetInterviewEvaluationTemplateDto
    {
        public int TotalPoint { get; set; }
        [JsonProperty("interviewEvaluationTem")]
        public List<InterviewQuestion> InterviewQuestions { get; set; }
    }
    public class InterviewQuestion
    {
        public int Number { get; set; }
        public double Points { get; set; }
        public bool IsTechnical { get; set; }
        public string Question { get; set; }
    }
}
