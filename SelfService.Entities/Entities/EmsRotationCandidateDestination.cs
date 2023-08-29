using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EmsRotationCandidateDestination:Entity
    {
        public string RequestOrder { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string SectorId { get; set; }
        public string SectorNameAr { get; set; }
        public string SectorNameEn { get; set; }
        public string GeneralDepartmentId { get; set; }
        public string GeneralDepartmentNameAr { get; set; }
        public string GeneralDepartmentNameEn { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentNameAr { get; set; }
        public string DepartmentNameEn { get; set; }
        public string DevisionId { get; set; }
        public string DevisionNameAr { get; set; }
        public string DevisionNameEn { get; set; }
        public string UnitId { get; set; }
        public string UnitNameAr { get; set; }
        public string UnitNameEn { get; set; }
        public string FuturePortId { get; set; }
        public string FuturePortNameAr { get; set; }
        public string FuturePortNameEn { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string ReasonOfUpdate { get; set; }
        public string FutureManagerId { get; set; }
        public string FutureManagerNameAr { get; set; }
        public string FutureManagerNameEn { get; set; }
        public bool PreferedPort { get; set; }
        public string CompensationData { get; set; }
        public string HRData { get; set; }
        public string CompensationUser { get; set; }
        public string HRBPUser { get; set; }
        public bool? IsAdded { get; set; }
        public bool? IsRemoved { get; set; }
        public bool? IsExempt { get; set; }
        public string JobId { get; set; }
        public string JobNameAr { get; set; }
        public string JobNameEn { get; set; }
        public bool? IsSendBack { get; set; }
        public string CompensationSendBackComment { get; set; }
        public Guid EMSRotationFlowId { get; set; }
        public virtual EMSRotationFlow EMSRotationFlow { get; set; }
    }
}


