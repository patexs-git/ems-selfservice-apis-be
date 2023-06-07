using Newtonsoft.Json;

namespace Youxel.Dtos.UserManager.ProfileDto
{
    public class JobAssignmentDto
    {
        [JsonProperty("grade")]
        public string Grade { get; set; }
        [JsonProperty("position")]
        public string Position { get; set; }
        [JsonProperty("positionar")]
        public string PositionAr { get; set; }
        [JsonProperty("sector")]
        public string Sector { get; set; }
        [JsonProperty("sectorar")]
        public string SectorAr { get; set; }
        [JsonProperty("division")]
        public string Division { get; set; }
        [JsonProperty("departmentName")]
        public string DepartmentName { get; set; }
        [JsonProperty("departmentNamear")]
        public string DepartmentNameAr { get; set; }
        [JsonProperty("departmentCode")]
        public string DepartmentCode { get; set; }
        [JsonProperty("sectionName")]
        public string SectionName { get; set; }
        [JsonProperty("sectionCode")]
        public string SectionCode { get; set; }
        [JsonProperty("businessGroupId")]
        public string BusinessGroupId { get; set; }
        [JsonProperty("businessGroupName")]
        public string BusinessGroupName { get; set; }
        [JsonProperty("lineMangerEmail")]
        public string LineMangerEmail { get; set; }
        [JsonProperty("lineManagerFullName")]
        public string LineManagerFullName { get; set; }
        [JsonProperty("lineManagerFullNamear")]
        public string LineManagerFullNameAr { get; set; }
        [JsonProperty("lineManagerEmployeeNumber")]
        public string LineManagerEmployeeNumber { get; set; }
        [JsonProperty("lineManagerPersonId")]
        public string LineManagerPersonId { get; set; }
        [JsonProperty("assignmentRegion")]
        public string AssignmentRegion { get; set; }
        [JsonProperty("assignmentRegionCode")]
        public string AssignmentRegionCode { get; set; }
        [JsonProperty("assignmentCity")]
        public string AssignmentCity { get; set; }
        [JsonProperty("assignmentCityCode")]
        public string AssignmentCityCode { get; set; }
        [JsonProperty("assignmentCountry")]
        public string AssignmentCountry { get; set; }
        [JsonProperty("organizationName")]
        public string OrganizationName { get; set; }
        [JsonProperty("level")]
        public string Level { get; set; }
        [JsonProperty("levelCode")]
        public string LevelCode { get; set; }
        [JsonProperty("isExecutive")]
        public string IsExecutive { get; set; }
        [JsonProperty("assignmentLocationCode")]
        public string AssignmentLocationCode { get; set; }
        [JsonProperty("assignmentLocation")]
        public string AssignmentLocation { get; set; }
        [JsonProperty("delegateManagerEmail")]
        public string DelegateManagerEmail { get; set; }
        [JsonProperty("hireDate")]
        public string HireDate { get; set; }
        [JsonProperty("delegateManagerFullName")]
        public string DelegateManagerFullName { get; set; }
        [JsonProperty("gradeId")]
        public string GradeId { get; set; }
        [JsonProperty("organizationCode")]
        public string OrganizationCode { get; set; }
        [JsonProperty("isOnNotice")]
        public string IsOnNotice { get; set; }
        [JsonProperty("terminationDate")]
        public string TerminationDate { get; set; }

    }
}
