using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EmployeeExemption : BaseEntity<Guid>
    {
        public string EmployeeId { get; set; }
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        public string JobCode { get; set; }
        public string JobTitleEn { get; set; }
        public string JobTitleAr { get; set; }
        public string LocationId { get; set; }
        public string LocationEn { get; set; }
        public string LocationAr { get; set; }
        public string SectorId { get; set; }
        public string SectorEn { get; set; }
        public string SectorAr { get; set; }
        public string GeneralDepartmentId { get; set; }
        public string GeneralDepartmentEn { get; set; }
        public string GeneralDepartmentAr { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentEn { get; set; }
        public string DepartmentAr { get; set; }
        public string DivisionId { get; set; }
        public string DivisionEn { get; set; }
        public string DivisionAr { get; set; }
        public string SectionId { get; set; }
        public string SectionEn { get; set; }
        public string SectionAr { get; set; }
        public string UnitId { get; set; }
        public string UnitEn { get; set; }
        public string UnitAr { get; set; }
        public DateTime ExemptionEndDate { get; set; }
        public bool IsDeleted { get; set; }

        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
    }
}
