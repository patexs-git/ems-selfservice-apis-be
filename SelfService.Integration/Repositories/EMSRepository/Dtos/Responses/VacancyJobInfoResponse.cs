using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class VacancyJobInfoResponse
    {
        [JsonProperty("jobInfo")]
        public VacancyJobInfo VacancyJobInfo { get; set; }
    }
    public class VacancyJobInfo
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
        [JsonProperty("generatDepartment_AR")]
        public string GeneralDepartmentAr { get; set; }
        [JsonProperty("departmentId")]
        public string DepartmentId { get; set; }
        [JsonProperty("department")]
        public string DepartmentEn { get; set; }
        [JsonProperty("department_AR")]
        public string DepartmentAr { get; set; }
        [JsonProperty("sectionId")]
        public string DivisionId { get; set; }
        [JsonProperty("section")]
        public string DivisionEn { get; set; }
        [JsonProperty("section_AR")]
        public string DivisionAr { get; set; }
        [JsonProperty("level5Id")]
        public string SectionId { get; set; }
        [JsonProperty("division")]
        public string SectionEn { get; set; }
        [JsonProperty("division_AR")]
        public string SectionAr { get; set; }
        [JsonProperty("level6Id")]
        public string UnitId { get; set; }
        [JsonProperty("unit")]
        public string UnitEn { get; set; }
        [JsonProperty("unit_AR")]
        public string UnitAr { get; set; }
        [JsonProperty("effectiveDate")]
        public string EffectiveDate { get; set; }      
        [JsonProperty("grade")]
        public string GradeEn { get; set; }
        [JsonProperty("grade_AR")]
        public string GradeAr { get; set; }      
        [JsonProperty("jobCode")]
        public string JobCode { get; set; }
        [JsonProperty("jobTitle")]
        public string JobTitleEn { get; set; }
        [JsonProperty("jobTitle_AR")]
        public string JobTitleAr { get; set; }      
        [JsonProperty("managerID")]
        public string ManagerId { get; set; }
        [JsonProperty("managerName")]
        public string ManagerNameEn { get; set; }
        [JsonProperty("managerName_AR")]
        public string ManagerNameAr { get; set; }
        [JsonProperty("positionID")]
        public string PositionId { get; set; }
        [JsonProperty("positionName")]
        public string PositionNameEn { get; set; }
        [JsonProperty("positionName_AR")]
        public string PositionNameAr { get; set; }
        [JsonProperty("vacant")]
        public bool? Vacant { get; set; }
        [JsonProperty("managerPositionId")]
        public string ManagerPositionId { get; set; }
        [JsonProperty("managerPosition_enName")]
        public string ManagerPositionNameEn { get; set; }
        [JsonProperty("managerPosition_arName")]
        public string ManagerPositionNameAr { get; set; }
        [JsonProperty("costCenterId")]
        public string CostCenterId { get; set; }
    }
}
