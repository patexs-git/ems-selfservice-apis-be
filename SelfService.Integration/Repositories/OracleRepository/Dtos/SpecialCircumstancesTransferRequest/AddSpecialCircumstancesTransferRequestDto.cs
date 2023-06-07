using Newtonsoft.Json;
using SelfService.Entities.Entities;
using System;

namespace SelfService.Integration.Repositories.OracleRepository.Dtos.SpecialCircumstancesTransferRequest
{
    public class AddSpecialCircumstancesTransferRequestDto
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
        [JsonProperty("email")]
        public string Email { get; set; }
        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("jobNumber")]
        public string JobNumber { get; set; }
        [JsonProperty("residenceNumber")]
        public string ResidenceNumber { get; set; }
        [JsonProperty("contractType")]
        public string ContractType { get; set; }

        [JsonProperty("jobDegree")]
        public string JobDegree { get; set; }
        [JsonProperty("assigned")]
        public bool? Assigned { get; set; }

        [JsonProperty("jobTit")]
        public string JobTitle { get; set; }
        [JsonProperty("empCat")]
        public string EmployeeCategory { get; set; }

        [JsonProperty("isLivingWithFamily")]
        public bool IsLivingWithFamilyInCurrentLocation { get; set; }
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
        [JsonProperty("serviceid")]
        public Guid ServiceId { get; set; }

        [JsonProperty("createdDate")]
        public DateTime? CreatedDate { get; set; }
        [JsonProperty("createdByUserId")]
        public string CreatedByUserId { get; set; }
        [JsonProperty("createdByEmail")]
        public string CreatedByEmail { get; set; }
        [JsonProperty("createdByNameEn")]
        public string CreatedByNameEn { get; set; }
        [JsonProperty("createdByNameAr")]
        public string CreatedByNameAr { get; set; }
        [JsonProperty("statusId")]
        public int? StatusId { get; set; }//not used yet
        [JsonProperty("requestPendingOnId")]
        public Guid? RequestPendingOnId { get; set; }//not used yet
    }
}
