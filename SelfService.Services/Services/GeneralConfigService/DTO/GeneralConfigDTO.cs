using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.GeneralConfigService.DTO
{
    public class GeneralConfigDTO : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public int MinGrade { get; set; }
        public int MaxNoAssignmentsPerYear { get; set; }
        public int NoDaysBeforeEnd { get; set; }
        public int MaxPercentagePerDept { get; set; }
    }
}
