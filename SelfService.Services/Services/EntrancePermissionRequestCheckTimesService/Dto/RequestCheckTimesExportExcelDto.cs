using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EntrancePermissionRequestCheckTimesService.Dto
{
  public  class RequestCheckTimesExportExcelDto
    {
        public string RequestId { get; set; }
        public string VisitorName { get; set; }
        public string NationalIdIqamaId { get; set; }
        public string MobileNumber { get; set; }
        public string CompanyName { get; set; }
        public string EmployeeName { get; set; }
        public string BuildingNumber { get; set; }
        public string FloorNumber { get; set; }
        public string CardNumber { get; set; }
        public string Location { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string? ModifiedByName { get; set; }
        public string? CreatedByName { get; set; }
    }
}
