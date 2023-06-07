using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using SelfService.Entities.Entities;
using SelfService.Services.Services.EntrancePermissionRequestCheckTimesService.Dto;
using Youxel.Entities;

namespace SelfService.Services.Services.EntrancePermissionService.Dto
{
  public  class PermissionRequestDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public string RequestOrder { get; set; }
        public string VisitorName { get; set; }
        public string NationalIdIqamaId { get; set; }
        public string MobileNumber { get; set; }
        public string CompanyName { get; set; }
        public string VisitReason { get; set; }
        public string VisitTime { get; set; }
        public string Department { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeMail { get; set; }
        public string EmployeePhoto { get; set; }
        public string BuildingNumber { get; set; }
        public string FloorNumber { get; set; }
        public string NumberOfDays { get; set; }
        public string Location { get; set; }
        public DateTime VisitDateTimeFrom { get; set; }
        public DateTime VisitDateTimeTo { get; set; }
        public string StatusName { get; set; }
        public int? StatusId { get; set; }

        public virtual EntrancePermissionRequestStatus Status { get; set; }
        public virtual List<RequestCheckTimesDto> RequestCheckingTimes { get; set; } 


    }
}
