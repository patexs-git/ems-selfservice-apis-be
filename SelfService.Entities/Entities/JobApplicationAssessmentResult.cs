using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class JobApplicationAssessmentResult : Entity
    {
        public double AssessmentResult { get; set; }
        public string Attachments { get; set; } //as json

        public Guid JobApplicationId { get; set; }
        public virtual JobApplication JobApplication { get; set; }

        //IAudited
        public string CreatedByUserId { get; set; }
        public string CreatedByNameEn { get; set; }
        public string CreatedByNameAr { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
