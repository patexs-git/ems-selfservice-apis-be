using System;

namespace SelfService.Domain.DTO.Surveys
{
    public class SubmitDto
    {
        public Guid SurveyId { get; set; }
        public Guid RequestId { get; set; }
        public string TicketId { get; set; }
        public SubmitJsonForm Questions { get; set; }
    }
}
