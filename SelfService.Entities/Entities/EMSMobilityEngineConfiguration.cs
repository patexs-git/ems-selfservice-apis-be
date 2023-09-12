using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSMobilityEngineConfiguration : BaseEntity<Guid>, IAudited
    {
        public bool PositionTitle { get; set; }
        public bool MobilityIndex { get; set; }
        public bool Grade { get; set; }
        //public bool LimitNoOfEmployeesPerDepartment { get; set; }
        public bool Department { get; set; }
        //public bool DummyDemographics { get; set; }
        public bool EmployeeCurrentPort { get; set; }
        public bool PreviousEmpViolationAtDestinationPort { get; set; }
        public bool EmpPreferredPort { get; set; }
        //public bool PortCPriority { get; set; }
        public bool EmpExemptedFromRotation { get; set; }
        public bool LimitOnNoOfSwapsPerEmp { get; set; }
        public int MaxNoOfSwapsPerEmp { get; set; }
        public bool IsDeleted { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
        public string EMSMobEngineConfigDetail { get; set; }
        public string MinGrade { get; set; }
        public int? AllowedDiffInGrade { get; set; }
        public int? MaxPerDept { get; set; }
        public int? ExemptionPeriod { get; set; }
        public int? DaysBeforeRotationEnd { get; set; }
        public Guid? SheetId { get; set; }
        public string SheetUrl { get; set; }
        public string SheetName { get; set; }
    }
}
