using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSCandidateRotationExtension : Entity
    {
        public string EmployeeId { get; set; }
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        public string ManagerId { get; set; }
        public string ManagerNameAr { get; set; }
        public string ManagerNameEn { get; set; }
        public string JobCode { get; set; }
        public string JobTitleAr { get; set; }
        public string JobTitleEn { get; set; }
        public string LocationId { get; set; }
        public string LocationAr { get; set; }
        public string LocationEn { get; set; }
        public DateTime? GovernorApprovalDate { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? TenureEndDate { get; set; } 
        public bool? IsDelete { get; set; }
        public bool? IsExtended { get; set; }
        public string RotationPeriodType { get; set; }
        public DateTime? ExtensionNotificationDate { get; set; }
        public Guid EMSRotationRequestId { get; set; }
        public virtual EMSRotationRequest RotationRequest { get; set; }
    }
}
