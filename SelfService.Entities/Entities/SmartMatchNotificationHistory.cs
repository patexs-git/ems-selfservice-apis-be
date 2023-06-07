using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
   public class SmartMatchNotificationHistory : Entity, IAudited
    {
        public Guid EmployeeId { get; set; }
        public Guid JobVacancyId { get; set; }
        public string EmployeeEmail { get; set; }
        public string Details { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
        public virtual JobVacancy JobVacancy { get; set; }
        public virtual EmployeeProfile Employee { get; set; }
    }
}
