using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class GeneralSettingsConfigurations : Entity, IAudited
    {
        public float JobVacanciesInCurrnetDept { get; set; }
        public int AllowedNumOfJobApplication { get; set; }
        public int NumOfActiveApplicationAtTime { get; set; }
        public bool IsDeleted { get; set; }
        public int MinNumOfCandidates { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get  ; set  ; }
        public DateTime? CreatedDate { get ; set  ; }
        public string CreatedById { get  ; set ; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get  ; set  ; }
        public virtual ICollection<JobVacancy> JobVacancy { get; set; } = new Collection<JobVacancy>();
    }
}
