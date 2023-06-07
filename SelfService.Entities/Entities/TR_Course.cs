using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class TR_Course : Entity
    {
        public string CourseTitleAr { get; set; }
        public string CourseTitleEn { get; set; }
        public string CourseDescriptionAr { get; set; }
        public string CourseDescriptionEn { get; set; }
        public string LearningObjectivesAr { get; set; }
        public string LearningObjectivesEn { get; set; }
        public string CompetencyType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string TotalDays { get; set; }
        public string Time { get; set; }
        public string CourseLocation { get; set; }
        public string ItemCode { get; set; }
        public string ClassCode { get; set; }
        public string VendorName { get; set; }
        public string CourseLanguage { get; set; }
        public float CourseEstimatedPrice { get; set; }
        public string LocationTypeAr { get; set; }
        public string LocationTypeEn { get; set; }
        public string DeliveryMethodAr { get; set; }
        public string DeliveryMethodEn { get; set; }
        public string CreatedBy { get; set; }
        public bool isCustomCourse { get; set; }
        public string Round { get; set; }
        public string TargetedCompetencies1 { get; set; }
        public string TargetedCompetencies2 { get; set; }
        public string TargetedCompetencies3 { get; set; }
        public string TargetedCompetencies4 { get; set; }
        public string TargetedCompetencies5 { get; set; }
        public string TargetedCompetencies6 { get; set; }
        public string TargetedCompetencies7 { get; set; }
        public string TargetedCompetencies8 { get; set; }
        public string CompetencyExternalCodes { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public virtual ICollection<TR_CourseTrainingBudget> CourseTrainingBudgets { get; set; } = new Collection<TR_CourseTrainingBudget>();
    }
}
