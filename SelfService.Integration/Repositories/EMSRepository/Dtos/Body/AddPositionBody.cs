using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Body
{
    public class AddPositionBody
    {
        [JsonProperty("newPosition")]
        public AddPositionDto AddPositionDto { get; set; }
    }
    public class AddPositionDto
    {
        [JsonProperty("businessUnitId")]
        public string SectorId { get; set; }
        [JsonProperty("costCenterId")]
        public string CostCenterId { get; set; }
        [JsonProperty("departmentId")]
        public string DepartmentId { get; set; }
        [JsonProperty("divisionId")]
        public string GeneralDepartmentId { get; set; }
        [JsonProperty("effectiveDate")]
        public string EffectiveDate { get; set; }
        [JsonProperty("employeeClass")]
        public string EmployeeClass { get; set; }
        [JsonProperty("grade")]
        public string Grade { get; set; }
        [JsonProperty("jobCode")]
        public string JobCode { get; set; }
        [JsonProperty("jobTitle")]
        public string JobTitle { get; set; }
        [JsonProperty("level5Id")]
        public string SectionId { get; set; }
        [JsonProperty("level6Id")]
        public string UnitId { get; set; }
        [JsonProperty("locationId")]
        public string LocationId { get; set; }
        [JsonProperty("managerID")]
        public string ManagerId { get; set; }
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonProperty("sectionId")]
        public string DivisionId { get; set; }
        [JsonProperty("positionCode")]
        public string PositionCode { get; set; }
    }
}
