namespace SelfService.Services.Services.JobApplication.Dto.Interview
{
    public class InterviewQuestionResultDto
    {
        public int Number { get; set; }
        public double Points { get; set; }
        public bool IsTechnical { get; set; }
        public string Question { get; set; }
        public string Note { get; set; }
        public double Rate { get; set; }
    }
}
