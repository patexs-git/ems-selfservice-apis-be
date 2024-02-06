using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class JobApplicationInterviewQuestionsResult : Entity
    {
        public string InterviewQuestionsDetails { get; set; }//as josn
        public string Comment { get; set; }
        public Guid JobApplicationId { get; set; }
        public virtual JobApplication JobApplication { get; set; }

        //IAudited
        public string CreatedByUserId { get; set; }
        public string CreatedByNameEn { get; set; }
        public string CreatedByNameAr { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
