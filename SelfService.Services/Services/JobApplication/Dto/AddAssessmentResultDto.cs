using Newtonsoft.Json;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class AddAssessmentResultDto
    {
        [JsonProperty("requestOrd")]
        public string RequestOrder { get; set; }
        [JsonProperty("assessmentRes")]
        public double AssessmentResult { get; set; }
        [JsonProperty("attachments")]
        public string Attachments { get; set; } //as json
    }
}
