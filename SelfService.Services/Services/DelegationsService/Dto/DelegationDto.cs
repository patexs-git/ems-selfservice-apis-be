using System;
using Youxel.Entities;

namespace SelfService.Services.Services.DelegationsService.Dto
{
  public  class DelegationDto : IEntityDto<Guid?>
  {
      public Guid? Id { get; set; }
      public string DelegateFrom { get; set; }
      public string DelegateFromName { get; set; }
      public string DelegateFromUserName { get; set; }
      public string DelegateFromImage { get; set; }
      public string DelegateTo { get; set; }
      public string DelegateToName { get; set; }
      public string DelegateToUserName { get; set; }
      public string DelegateToJobTitle { get; set; }
      public string DelegateToImage { get; set; }
      public DateTime? StartDate { get; set; }
      public DateTime? EndDate { get; set; }
      public string LeaveId { get; set; }
      public string LeaveType { get; set; }
      public string LeaveTypeNameEn { get; set; }
      public string LeaveTypeNameAr { get; set; }
      public string LeaveTypeName { get; set; }
      public string LeaveActionType { get; set; }
      public string DelegateType { get; set; }
      public bool IsEditable { get; set; }
      public bool? IsActive { get; set; }
  }
}