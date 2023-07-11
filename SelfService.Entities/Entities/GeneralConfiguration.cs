using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class GeneralConfiguration : BaseEntity<Guid>
    {
        public int MinGrade { get; set; }
        public int MaxNoAssignmentsPerYear { get; set; }
        public int NoDaysBeforeEnd { get; set; }
        public int MaxPercentagePerDept { get; set; }

    }
}
