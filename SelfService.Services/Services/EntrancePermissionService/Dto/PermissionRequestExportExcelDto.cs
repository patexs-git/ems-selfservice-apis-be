using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EntrancePermissionService.Dto
{
  public  class PermissionRequestExportExcelDto
    {
        public string RequestId { get; set; }
        public string VisitorName { get; set; }
        public string NationalIdIqamaId { get; set; }
        public string MobileNumber { get; set; }
        public string CompanyName { get; set; }
        public string VisitReason { get; set; }
        public string VisitTime { get; set; }
        public string Department { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeMail { get; set; }
        public string BuildingNumber { get; set; }
        public string FloorNumber { get; set; }
        public string NumberOfDays { get; set; }
        public string Location { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string Status { get; set; }

    }
}
