using Newtonsoft.Json;
using System.Collections.Generic;

namespace SelfService.Domain.DTOS.JobApplication
{
    public class AddJobApplicationDto
    {
        //[JsonProperty("empInformation")]
        //public AddEmployeeInformationDto EmployeeInformation { get; set; }
        public bool HasRelatives { get; set; }
        public List<AddRelativesDeclarationDto> RelativesDeclarations { get; set; }
        public string LinkedInLink { get; set; }
        public string Attachments { get; set; }//as json
    }

    //public class AddEmployeeInformationDto
    //{
    //    public string JobCode { get; set; }
    //    public string JobTitleEn { get; set; }
    //    public string JobTitleAr { get; set; }
    //    public string EmployeeNameEn { get; set; }
    //    public string EmployeeNameAr { get; set; }
    //    [JsonProperty("employeeCode")]
    //    public string EmployeeId { get; set; }
    //    public string JobGrade { get; set; }
    //    [JsonProperty("yearsofexperience")]
    //    public string Experience { get; set; }
    //    public string Competency { get; set; }
    //    public string Major { get; set; }//Specialization
    //    public string Qualification { get; set; }
    //    //Levels
    //    public string LocationId { get; set; }
    //    public string LocationEn { get; set; }
    //    public string LocationAr { get; set; }
    //    // Current level 1
    //    public string SectorId { get; set; }
    //    [JsonProperty("sectorEN")]
    //    public string SectorEn { get; set; }
    //    [JsonProperty("sectorAR")]
    //    public string SectorAr { get; set; }
    //    // Current level 2
    //    public string GeneralDepartmentId { get; set; }
    //    [JsonProperty("generalDepartmentEN")]
    //    public string GeneralDepartmentEn { get; set; }
    //    [JsonProperty("generalDepartmentAR")]
    //    public string GeneralDepartmentAr { get; set; }
    //    // Current level 3
    //    public string DepartmentId { get; set; }
    //    [JsonProperty("departmentEN")]
    //    public string DepartmentEn { get; set; }
    //    [JsonProperty("departmentAR")]
    //    public string DepartmentAr { get; set; }
    //    // Current level 4
    //    public string DevisionId { get; set; }
    //    [JsonProperty("devisionEN")]
    //    public string DevisionIdEn { get; set; }
    //    [JsonProperty("devisionAR")]
    //    public string DevisionIdAr { get; set; }
    //    // Current level 5
    //    public string SectionId { get; set; }
    //    [JsonProperty("sectionEN")]
    //    public string SectionEn { get; set; }
    //    [JsonProperty("sectionAR")]
    //    public string SectionAr { get; set; }
    //    // Current level 6
    //    public string UnitId { get; set; }
    //    [JsonProperty("unitEN")]
    //    public string UnitEn { get; set; }
    //    [JsonProperty("unitAR")]
    //    public string UnitAr { get; set; }
    //}

    public class AddRelativesDeclarationDto
    {
        public string EmployeeId { get; set; }
        public string EmployeeEmail { get; set; }
        public string EmployeeName { get; set; }
        public string JobTitle { get; set; }
        public string RelativeRelationshipId { get; set; }
        public string RelativeRelationshipName { get; set; }
        public string Department { get; set; }
        public string Location { get; set; }
    }
}
