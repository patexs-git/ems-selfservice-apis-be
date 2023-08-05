using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmsReport
{
    public class EMSReportTransferProcessResponse
    {
        [JsonProperty("statusId")]
        public int StatusId { get; set; }
        [JsonProperty("gradeEn")]
        public string GradeEn { get; set; }
        [JsonProperty("gradeAr")]
        public string GradeAr { get; set; }
        [JsonProperty("sectorId")]
        public string SectorId { get; set; }
        [JsonProperty("sectorEn")]
        public string SectorEn { get; set; }
        [JsonProperty("sectorAr")]
        public string SectorAr { get; set; }
        [JsonProperty("sourPortId")]
        public string SourcePortId { get; set; }//location
        [JsonProperty("sourPortEn")]
        public string SourcePortEn { get; set; }
        [JsonProperty("sourPortAr")]
        public string SourcePortAr { get; set; }
        [JsonProperty("destPortId")]
        public string DestinsionPortId { get; set; }
        [JsonProperty("destPortEn")]
        public string DestinsionPortEn { get; set; }
        [JsonProperty("destPortAr")]
        public string DestinsionPortAr { get; set; }
        [JsonProperty("finanicalImpact")]
        public bool? FinanicalImpact { get; set; }
        [JsonProperty("jobName")]
        public string JobTitle { get; set; }
        [JsonIgnore]
        public bool IsDeleted { get; set; }
        [JsonIgnore]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        [JsonProperty("reqId")]
        public Guid? RequestId { get; set; }
        [JsonProperty("empId")]
        public string EmployeeId { get; set; }
        [JsonProperty("empName")]
        public string EmployeeName { get; set; }
        [JsonProperty("enrollDate")]
        public DateTime? EnrollDate { get; set; }
        [JsonProperty("currSector")]
        public string CurrentSector { get; set; }
        [JsonProperty("currGeneralDept")]
        public string CurrentGeneralDepartment { get; set; }
        [JsonProperty("currDept")]
        public string CurrentDepartment { get; set; }
        [JsonProperty("currDivision")]
        public string CurrentDivision { get; set; }
        [JsonProperty("currSection")]
        public string CurrentSection { get; set; }
        [JsonProperty("currUnit")]
        public string CurrentUnit { get; set; }
        [JsonProperty("currLoc")]
        public string CurrentLocation { get; set; }
        [JsonProperty("currLineManager")]
        public string CurrentLineManager { get; set; }
        [JsonProperty("currJobCode")]
        public string CurrentJobCode { get; set; }
        [JsonProperty("upComSector")]
        public string UpComingSector { get; set; }
        [JsonProperty("upComGeneralDept")]
        public string UpComingGeneralDepartment { get; set; }
        [JsonProperty("upComDept")]
        public string UpComingDepartment { get; set; }
        [JsonProperty("upComDivision")]
        public string UpComingDivision { get; set; }
        [JsonProperty("upComSection")]
        public string UpComingSection { get; set; }
        [JsonProperty("upComUnit")]
        public string UpComingUnit { get; set; }
        [JsonProperty("just")]
        public string Justification { get; set; }
        [JsonProperty("feqrManagerAction")]
        public string RequesterManagerAction { get; set; }
        [JsonProperty("feqrManagerActionDate")]
        public DateTime? RequesterManagerActionDate { get; set; }
        [JsonProperty("feqrManagerNote")]
        public string RequesterManagerNote { get; set; }
        [JsonProperty("furManagerAction")]
        public string FutureManagerAction { get; set; }
        [JsonProperty("furManagerActionDate")]
        public DateTime? FutureManagerActionDate { get; set; }
        [JsonProperty("furManagerNote")]
        public string FutureManagerNote { get; set; }
        [JsonProperty("ndManagerAction")]
        public string SecondManagerAction { get; set; }
        [JsonProperty("ndManagerActiondate")]
        public DateTime? SecondManagerActionDate { get; set; }
        [JsonProperty("ndManagerNote")]
        public string SecondManagerNote { get; set; }
    }
}
