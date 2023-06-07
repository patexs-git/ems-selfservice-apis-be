using Newtonsoft.Json;
using System;
using Youxel.Entities;

namespace SelfService.Services.Services.AdminDashboard.Dto
{
    public class AddAdminDashboardRequestListDto : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get; set; }
        [JsonProperty("reqId")]
        public Guid RequestId { get; set; }
        [JsonProperty("reqOrd")]
        public string RequestOrder { get; set; }
        //Employee Info
        [JsonProperty("empId")]
        public string EmployeeId { get; set; }
        [JsonProperty("empName")]
        public string EmployeeName { get; set; }
        [JsonProperty("jobTit")]
        public string JobTitle { get; set; }
        [JsonProperty("empCat")]
        public string EmployeeCategory { get; set; }
        [JsonProperty("startDate")]//hiring date
        public string StartDate { get; set; }
        [JsonProperty("curLocKey")]
        public string CurrentLocationKey { get; set; }
        [JsonProperty("curLocName")]
        public string CurrentLocationName { get; set; }
        [JsonProperty("curSectorKey")]
        public string CurrentSectorKey { get; set; }
        [JsonProperty("curSectorName")]
        public string CurrentSectorName { get; set; }
        [JsonProperty("curDepKey")]
        public string CurrentDepartmentKey { get; set; }
        [JsonProperty("curDepName")]
        public string CurrentDepartmentName { get; set; }
        [JsonProperty("maritalStus")]
        public string MaritalStatus { get; set; }

        //Transfer Data
        [JsonProperty("newLocKey")]
        public string NewLocationKey { get; set; }
        [JsonProperty("newLocName")]
        public string NewLocationName { get; set; }
        [JsonProperty("newSectorKey")]
        public string NewSectorKey { get; set; }
        [JsonProperty("newSectorName")]
        public string NewSectorName { get; set; }
        [JsonProperty("newGenDeptKey")]
        public string NewGeneralDepartmentKey { get; set; }
        [JsonProperty("newGenDeptName")]
        public string NewGeneralDepartmentName { get; set; }
        [JsonProperty("newDeptKey")]
        public string NewDepartmentKey { get; set; }
        [JsonProperty("newDeptName")]
        public string NewDepartmentName { get; set; }
        [JsonProperty("newDivKey")]
        public string NewDivisionKey { get; set; }
        [JsonProperty("newDivName")]
        public string NewDivisionName { get; set; }
        [JsonProperty("newSectionKey")]
        public string NewSectionKey { get; set; }
        [JsonProperty("newSectionName")]
        public string NewSectionName { get; set; }
        [JsonProperty("newUnitKey")]
        public string NewUnitKey { get; set; }
        [JsonProperty("newUnitName")]
        public string NewUnitName { get; set; }
        [JsonProperty("spCaseTypeKey")]
        public string SpecialCaseTypeKey { get; set; }
        [JsonProperty("spCaseTypeName")]
        public string SpecialCaseTypeName { get; set; }
        [JsonProperty("spCaseCatKey")]
        public string SpecialCaseCategoryKey { get; set; }
        [JsonProperty("spCaseCatName")]
        public string SpecialCaseCategoryName { get; set; }
        [JsonProperty("caseDesc")]
        public string CaseDescription { get; set; }
        [JsonProperty("note")]
        public string Notes { get; set; }
        [JsonProperty("grade")]
        public string Grade { get; set; }       
        [JsonProperty("isLivingWithFamily")]
        public bool IsLivingWithFamilyInCurrentLocation { get; set; }
    }

}
