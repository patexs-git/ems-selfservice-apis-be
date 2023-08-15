using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EmployeeExemption : BaseEntity<Guid>, IAudited
    {
        public string EmployeeId { get; set; }
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        public string SectorId { get; set; }
        public string SectorNameEn { get; set; }
        public string SectorNameAr { get; set; }
        public string LocationId { get; set; }
        public string LocationNameEn { get; set; }
        public string LocationNameAr { get; set; }
        public DateTime ExemptionEndDate { get; set; }
        public bool IsDeleted { get; set; }

        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
    }
}
