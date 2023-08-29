using Newtonsoft.Json;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmsReport
{
    public class EMSReportTempAssignResponse
    {
        [JsonProperty("requestId")]
        public Guid? RequestId { get; set; }
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }
        [JsonProperty("requestDate")]
        public DateTime? RequestDate { get; set; }
        [JsonProperty("pendingOnRoleEn")]
        public string PendingOnRoleEn { get; set; }
        [JsonProperty("pendingOnRoleAr")]
        public string PendingOnRoleAr { get; set; }
        [JsonProperty("requestStatusId")]
        public int? statusId { get; set; }
        [JsonProperty("requestStatusEn")]
        public string statusEn { get; set; }
        [JsonProperty("requestStatusAr")]
        public string statusAr { get; set; }
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
        [JsonProperty("employeeName")]
        public string EmployeeName { get; set; }
        [JsonProperty("enrollDate")]
        public DateTime? EnrollDate { get; set; }
        [JsonProperty("currentDepartmentEn")]
        public string CurrentDeptEn { get; set; }
         [JsonProperty("currentDepartmentAr")]
        public string CurrentDeptAr { get; set; }
        [JsonProperty("currentSectionEn")]
        public string CurrentSectionEn { get; set; }
         [JsonProperty("currentSectionAr")]
        public string CurrentSectionAr { get; set; }
        [JsonProperty("currentLocationEn")]
        public string CurrentLocEn { get; set; }
         [JsonProperty("currentLocationAr")]
        public string CurrentLocAr { get; set; }
        [JsonProperty("currentLineManager")]
        public string CurrentLineManager { get; set; } // Job Id
        [JsonProperty("currentJobCode")]
        public string CurrentJobCode { get; set; }
        [JsonProperty("upComingDeptEn")]
        public string UpComingDepartmentEn { get; set; }
        [JsonProperty("upComingDeptAr")]
        public string UpComingDepartmentAr { get; set; }
        [JsonProperty("upComingSecEn")]
        public string UpComingSectionEn { get; set; }
        [JsonProperty("upComingSecAr")]
        public string UpComingSectionAr { get; set; }
        [JsonProperty("moveFromDate")]
        public DateTime? MovingFromDate { get; set; }
        [JsonProperty("moveToDate")]
        public DateTime? MovingToDate { get; set; }
        [JsonProperty("justification")]
        public string Justification { get; set; }
        [JsonProperty("RequesterLastUpdateDate")]
        public DateTime? ReqLastUpdateDate { get; set; }
        [JsonProperty("requesterManagerActionEn")]
        public string RequesterManagerActionEn { get; set; }
        [JsonProperty("requesterManagerActionAr")]
        public string RequesterManagerActionAr { get; set; }
        [JsonProperty("requesterManagerActionDate")]
        public DateTime? RequesterManagerActionDate { get; set; }
        [JsonProperty("requesterManagerActionNote")]
        public string RequesterManagerActionNote { get; set; }
        [JsonProperty("futureManagerActionEn")]
        public string FutureManagerActionEn { get; set; }
        [JsonProperty("futureManagerActionAr")]
        public string FutureManagerActionAr { get; set; }
        [JsonProperty("futureManagerActionDate")]
        public DateTime? FutureManagerActionDate { get; set; }
        [JsonProperty("futureManagerActionNote")]
        public string FutureManagerActionNote { get; set; }
        [JsonProperty("secondManagerActionEn")]
        public string SecondManagerActionEn { get; set; }
        [JsonProperty("secondManagerActionAr")]
        public string SecondManagerActionAr { get; set; }
        [JsonProperty("secondManagerActionDate")]
        public DateTime? SecondManagerActionDate { get; set; }
        [JsonProperty("secondManagerActionNote")]
        public string SecondManagerActionNote { get; set; }
        [JsonProperty("portManagerActionEn")]
        public string PortManagerActionEn { get; set; }
        [JsonProperty("portManagerActionAr")]
        public string PortManagerActionAr { get; set; }
        [JsonProperty("portManagerActionDate")]
        public DateTime? PortManagerActionDate { get; set; }
        [JsonProperty("portManagerActionNote")]
        public string PortManagerActionNote { get; set; }
    }
}
