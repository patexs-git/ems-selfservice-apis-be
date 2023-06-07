using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class Delegations : Entity, IAudited
    {
        public string DelegateFrom { get; set; }
        public string DelegateFromName { get; set; }
        public string DelegateFromUserName { get; set; }
        public string DelegateFromNameAr { get; set; }
        public string DelegateTo { get; set; }
        public string DelegateToName { get; set; }
        public string DelegateToNameAr { get; set; }
        public string DelegateToUserName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string LeaveId { get; set; }
        public string LeaveType { get; set; }
        public string LeaveTypeNameEn { get; set; }
        public string LeaveTypeNameAr { get; set; }
        public string LeaveActionType { get; set; }
        public string DelegateType { get; set; }
        public bool? IsActive { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
    }
}