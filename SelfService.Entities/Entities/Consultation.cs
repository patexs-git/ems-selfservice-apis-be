using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class Consultation : Entity
    {
        public Guid RequestId { get; set; }
        public string Question { get; set; }
        public string QuestionAttachments { get; set; }
        public string AskedByNameEn { get; set; }
        public string AskedByNameAr { get; set; }
        public string AskedByJobTitleAr { get; set; }
        public string AskedByJobTitleEn { get; set; }
        public string AskedByDepartmentNameEn { get; set; }
        public string AskedByDepartmentNameAr { get; set; }
        public string AskedByPersonId { get; set; }
        public string CreatedByUserId { get; set; }
        public DateTime? QuestionDate { get; set; } = DateTime.UtcNow;
        public string ConsultantEmail  { get; set; }
        public string Answer { get; set; }
        public string AnswerAttachments { get; set; }
        public string AnsweredByNameEn { get; set; }
        public string AnsweredByNameAr { get; set; }
        public string AnsweredByJobTitleAr { get; set; }
        public string AnsweredByJobTitleEn { get; set; }
        public string AnsweredDepartmentNameEn { get; set; }
        public string AnsweredDepartmentNameAr { get; set; }
        public string AnsweredByPersonId { get; set; }
        public string ModifiedByUserId { get; set; }
        public DateTime? AnswerDate { get; set; }
        public virtual Request Request { get; set; }
    }
}
