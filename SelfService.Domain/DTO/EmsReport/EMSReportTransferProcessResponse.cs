using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmsReport
{
    public class EMSReportTransferProcessResponse
    {
        [JsonProperty("statusId")]
        public int? StatusId { get; set; }
        [JsonProperty("statusAr")]
        public string StatusAr { get; set; }
        [JsonProperty("statusEn")]
        public string StatusEn { get; set; }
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
        [JsonProperty("currSectorEn")]
        public string CurrentSectorEn { get; set; }
        [JsonProperty("currSectorAr")]
        public string CurrentSectorAr { get; set; }
        [JsonProperty("currGeneralDeptEn")]
        public string CurrentGeneralDepartmentEn { get; set; }
         [JsonProperty("currGeneralDeptAr")]
        public string CurrentGeneralDepartmentAr { get; set; }
        [JsonProperty("currDeptEn")]
        public string CurrentDepartmentEn { get; set; }
        [JsonProperty("currDeptAr")]
        public string CurrentDepartmentAr { get; set; }
        [JsonProperty("currDivisionEn")]
        public string CurrentDivisionEn { get; set; }
        [JsonProperty("currDivisionAr")]
        public string CurrentDivisionAr { get; set; }
        [JsonProperty("currSectionEn")]
        public string CurrentSectionEn { get; set; }
        [JsonProperty("currSectionAr")]
        public string CurrentSectionAr { get; set; }
        [JsonProperty("currUnitEn")]
        public string CurrentUnitEn { get; set; }
        [JsonProperty("currUnitAr")]
        public string CurrentUnitAr { get; set; }
        [JsonProperty("currLineManager")]
        public string CurrentManagerId { get; set; }
        [JsonProperty("currJobCode")]
        public string CurrentJobCode { get; set; }
        [JsonProperty("upComSectorEn")]
        public string UpComingSectorEn { get; set; }
        [JsonProperty("upComSectorAr")]
        public string UpComingSectorAr { get; set; }
        [JsonProperty("upComGeneralDeptEn")]
        public string UpComingGeneralDepartmentEn { get; set; }
        [JsonProperty("upComGeneralDeptAr")]
        public string UpComingGeneralDepartmentAr { get; set; }
        [JsonProperty("upComDeptEn")]
        public string UpComingDepartmentEn { get; set; }
        [JsonProperty("upComDeptAr")]
        public string UpComingDepartmentAr { get; set; }
        [JsonProperty("upComDivisionEn")]
        public string UpComingDivisionEn { get; set; }
        [JsonProperty("upComDivisionAr")]
        public string UpComingDivisionAr { get; set; }
        [JsonProperty("upComSectionEn")]
        public string UpComingSectionEn { get; set; }
        [JsonProperty("upComSectionAr")]
        public string UpComingSectionAr { get; set; }
        [JsonProperty("upComUnitEn")]
        public string UpComingUnitEn { get; set; }
        [JsonProperty("upComUnitAr")]
        public string UpComingUnitAr { get; set; }
        [JsonProperty("just")]
        public string Justification { get; set; }
      
        [JsonProperty("furManagerGmbun1ActionEn")]
        public string FutureManagerGmbun1ActionEn { get; set; }
        [JsonProperty("furManagerGmbun1ActionAr")]
        public string FutureManagerGmbun1ActionAr { get; set; }
        [JsonProperty("furManagerGmbun2ActionEn")]
        public string FutureManagerGmbun2ActionEn { get; set; }
        [JsonProperty("furManagerGmbun2ActionAr")]
        public string FutureManagerGmbun2ActionAr { get; set; }
        [JsonProperty("furManagerGmbun3ActionEn")]
        public string FutureManagerGmbun3ActionEn { get; set; }
        [JsonProperty("furManagerGmbun3ActionAr")]
        public string FutureManagerGmbun3ActionAr { get; set; }
        [JsonProperty("furManagerActionDate")]
        public DateTime? FutureManagerActionDate { get; set; }
        [JsonProperty("furManagerNote")]
        public string FutureManagerNote { get; set; }
        [JsonProperty("secManagerActionEn")]
        public string SecondManagerActionEn { get; set; }
        [JsonProperty("secManagerActionAr")]
        public string SecondManagerActionAr { get; set; }
        [JsonProperty("secManager2ActionEn")]
        public string SecondManager2ActionEn { get; set; }
        [JsonProperty("secManager2ActionAr")]
        public string SecondManager2ActionAr { get; set; }
        [JsonProperty("secManager3ActionEn")]
        public string SecondManager3ActionEn { get; set; }
        [JsonProperty("secManager3ActionAr")]
        public string SecondManager3ActionAr { get; set; }
        [JsonProperty("secManagerActiondate")]
        public DateTime? SecondManagerActionDate { get; set; }
        [JsonProperty("secManagerNote")]
        public string SecondManagerNote { get; set; }
    }
}
