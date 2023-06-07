using System;

namespace SelfService.Services.Services.ConsultationService.Dto
{
    public class UpdateConsultationDto
    {
        public Guid Id { get; set; }
        public string Answer { get; set; }
        public string AnswerAttachments { get; set; }
    }
}
