using System;

namespace SelfService.Services.Services.ConsultationService.Dto
{
    public class AddConsultationDto
    {
        public Guid RequestId { get; set; }
        public string Question { get; set; }
        public string QuestionAttachments { get; set; }
        public string ConsultantEmail { get; set; }
    }
}
