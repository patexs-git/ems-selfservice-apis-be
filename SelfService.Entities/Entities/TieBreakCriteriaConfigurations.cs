using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class TieBreakCriteriaConfigurations : Entity ,IAudited
    {
        public string TieBreakCriteriaConfigDetail { get; set; }
        public float TotalPercentageYearOfExperienceInZatca { get; set; }
        public float TotalPercentageOfLevelEducation { get; set; }
        public float AveragePercentagePerformanceLastTwoYear { get; set; }
        public bool IsDeleted { get; set; } = false;
        public string ModifiedByName { get ; set ; }
        public string CreatedByName { get; set ; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set ; }
        public DateTime? ModifiedDate { get ; set ; }
        public string ModifiedById { get; set; }
        public virtual ICollection<JobVacancy> JobVacancy { get; set; } = new Collection<JobVacancy>();
    }
}
