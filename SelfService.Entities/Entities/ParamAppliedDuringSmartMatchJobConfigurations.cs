using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class ParamAppliedDuringSmartMatchJobConfigurations : Entity, IAudited
    {
        public bool JobFamily { get; set; }
        public bool YearsOfExperience { get; set; }
        public bool Education { get; set; }
        public bool Competency { get; set; }
        public float CompetencyMatchPercentage { get; set; }
        public int NumOfCompetencyForMatching { get; set; }
        public bool IsDeleted { get; set; } = false;
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }  
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }  
        public string ModifiedById { get; set; }
        public virtual ICollection<JobVacancy> JobVacancy { get; set; } = new Collection<JobVacancy>();
    }
}
