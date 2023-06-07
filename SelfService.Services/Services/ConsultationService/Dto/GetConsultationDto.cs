using SelfService.Domain.DTO;
using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.ConsultationService.Dto
{
    public class GetConsultationDto
    {
        public Guid Id { get; set; }
        public Guid RequestId { get; set; }
        public string Question { get; set; }
        public List<AttachmentDto> QuestionAttachments { get; set; }
        public string Answer { get; set; }
        public List<AttachmentDto> AnswerAttachments { get; set; }
        public string AnsweredByNameEn { get; set; }
        public string AnsweredByNameAr { get; set; }
        public string AnsweredByJobTitleAr { get; set; }
        public string AnsweredByJobTitleEn { get; set; }
        public string AnsweredDepartmentNameEn { get; set; }
        public string AnsweredDepartmentNameAr { get; set; }
        public long? DaysRequested { get; set; }
    }
}
