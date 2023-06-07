using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class InterviewEvaluationTemplateConfigurations : Entity, IAudited
    {
        public string InterviewTempDetails { get; set; }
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
