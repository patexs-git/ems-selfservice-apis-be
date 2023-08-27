using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmsReport
{
    public class EMSReportTempAssignRequest
    {
        [JsonProperty("dateFrom")]
        public DateTime? DateFrom { get; set; }
        [JsonProperty("dateTo")]
        public DateTime? DateTo { get; set; }
        [JsonProperty("employeeEmail")]
        public string EmployeeEmail { get; set; }
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonProperty("status")]
        public List<int?> Status { get; set; }
    }

    public class EMSTempAssignReportDto
    {
        public Guid? RequestId { get; set; }
        public string RequestOrder { get; set; }
        public DateTime? RequestDate =>DateTime.Now;
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? EnrollDate { get; set; }
        public string CurrentDepartmentEn { get; set; }
        public string CurrentDepartmentAr { get; set; }
        public string CurrentSectionEn { get; set; }
        public string CurrentSectionAr { get; set; }
        public string CurrentLocationEn { get; set; }
        public string CurrentLocationAr { get; set; }
        public string CurrentLineManager { get; set; } // Job Id
        public string CurrentJobCode { get; set; }
        public string UpComingDepartmentEn { get; set; }
        public string UpComingDepartmentAr { get; set; }
        public string UpComingSectionEn { get; set; }
        public string UpComingSectionAr { get; set; }
        public DateTime? MovingFromDate { get; set; }
        public DateTime? MovingToDate { get; set; }
        public string Justification { get; set; }
        public int statusId { get; set; }
        public string GradeEn { get; set; }
        public string GradeAr { get; set; }
        public string JobTitle { get; set; }
        public string SectorId { get; set; }
        public string SectorEn { get; set; }
        public string SectorAr { get; set; }
    }
}
