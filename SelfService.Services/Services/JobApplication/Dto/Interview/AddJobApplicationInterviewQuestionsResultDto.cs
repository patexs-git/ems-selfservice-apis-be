using Newtonsoft.Json;

namespace SelfService.Services.Services.JobApplication.Dto.Interview
{
    public class AddJobApplicationInterviewQuestionsResultDto
    {
        [JsonProperty("requestOrd")]
        public string RequestOrder { get; set; }
        [JsonProperty("interviewQuesDet")]
        public string InterviewQuestionsDetails { get; set; }//as josn
        [JsonProperty("comment")]
        public string Comment { get; set; }
    }
}
