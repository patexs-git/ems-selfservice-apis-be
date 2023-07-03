using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EmployeeInfoResponse
    {
        [JsonProperty("employeeInfo")]
        public EmployeeInfo EmployeeInfo { get; set; }
    }
    public class EmployeeInfo
    {
        [JsonProperty("locationId")]
        public string LocationId { get; set; }
        [JsonProperty("location")]
        public string LocationEn { get; set; }
        [JsonProperty("location_AR")]
        public string LocationAr { get; set; }
        [JsonProperty("businessUnitId")]
        public string SectorId { get; set; }
        [JsonProperty("sectorDeputyship")]
        public string SectorEn { get; set; }
        [JsonProperty("sectorDeputyship_AR")]
        public string SectorAr { get; set; }
        [JsonProperty("divisionId")]
        public string GeneralDepartmentId { get; set; }
        [JsonProperty("generalDepartment")]
        public string GeneralDepartmentEn { get; set; }
        [JsonProperty("generalDepartment_AR")]
        public string GeneralDepartmentAr { get; set; }
        [JsonProperty("departmentId")]
        public string DepartmentId { get; set; }
        [JsonProperty("department")]
        public string DepartmentEn { get; set; }
        [JsonProperty("department_AR")]
        public string DepartmentAr { get; set; }
        [JsonProperty("sectionId")]
        public string DivisionId { get; set; }
        [JsonProperty("division")]
        public string DivisionEn { get; set; }
        [JsonProperty("division_AR")]
        public string DivisionAr { get; set; }
        [JsonProperty("level5Id")]
        public string SectionId { get; set; }
        [JsonProperty("section")]
        public string SectionEn { get; set; }
        [JsonProperty("section_AR")]
        public string SectionAr { get; set; }
        [JsonProperty("level6Id")]
        public string UnitId { get; set; }
        [JsonProperty("unit")]
        public string UnitEn { get; set; }
        [JsonProperty("unit_AR")]
        public string UnitAr { get; set; }
        [JsonProperty("employeeCategory")]
        public string CategoryEn { get; set; }
        [JsonProperty("employeeCategory_AR")]
        public string CategoryAr { get; set; }
        [JsonProperty("employeeID")]
        public string Id { get; set; }
        [JsonProperty("employeeName")]
        public string NameEn { get; set; }
        [JsonProperty("employeeName_AR")]
        public string NameAr { get; set; }
        [JsonProperty("grade")]
        public string GradeEn { get; set; }
        [JsonProperty("grade_AR")]
        public string GradeAr { get; set; }
        [JsonProperty("hiringDate")]
        public string HiringDate { get; set; }
        [JsonProperty("jobTitle")]
        public string JobTitleEn { get; set; }
        [JsonProperty("jobTitle_AR")]
        public string JobTitleAr { get; set; }
        [JsonProperty("livingStatusID")]
        public string LivingStatusId { get; set; }
        [JsonProperty("livingStatus")]
        public string LivingStatusEn { get; set; }
        [JsonProperty("livingStatus_AR")]
        public string LivingStatusAr { get; set; }
        [JsonProperty("maritalStatus")]
        public string MaritalStatusEn { get; set; }
        [JsonProperty("maritalStatus_AR")]
        public string MaritalStatusAr { get; set; }
        [JsonProperty("positionID")]
        public string PositionId { get; set; }

        [JsonProperty("lastYearPerformance")]
        public string LastYearPerformance { get; set; }

        [JsonProperty("yearBeforePerformance")]
        public string YearBeforePerformance { get; set; }

        [JsonProperty("lineManager")]
        public string  LineManager { get; set; }
        [JsonProperty("jobCode")]
        public string JobCode { get; set; }
      
    }
}
