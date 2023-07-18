using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSGeneralConfiguration : BaseEntity<Guid>, IAudited
    {
        public int MinGrade { get; set; }
        public int MaxNoAssignmentsPerYear { get; set; }
        public int NoDaysBeforeEnd { get; set; }
        public int MaxPercentagePerDept { get; set; }
        public bool IsDeleted { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
    }
}
