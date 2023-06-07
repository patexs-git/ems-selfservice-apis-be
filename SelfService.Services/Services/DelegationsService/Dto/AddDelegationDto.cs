using System;
using System.Collections.Generic;
using System.Text;
using ServiceStack.DataAnnotations;
using Youxel.Entities;

namespace SelfService.Services.Services.DelegationsService.Dto
{
  public  class AddDelegationDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public string DelegationId { get; set; }
        [Required]
        public string DelegateFrom { get; set; }
        [Required]
        public string DelegateFromName { get; set; }
        [Required]
        public string DelegateTo { get; set; }
        [Required]
        public string DelegateToName { get; set; }
        [Required]
        public DateTime? StartDate { get; set; }
        [Required]
        public DateTime? EndDate { get; set; }
       
        public string LeaveId { get; set; }
       
        public string LeaveType { get; set; }
       
        public string LeaveTypeNameEn { get; set; }
      
        public string LeaveTypeNameAr { get; set; }
      
        public string LeaveActionType { get; set; }
        [Required]
        public string DelegateType { get; set; }
        [Required]
        public bool? IsActive { get; set; }
    }
}
