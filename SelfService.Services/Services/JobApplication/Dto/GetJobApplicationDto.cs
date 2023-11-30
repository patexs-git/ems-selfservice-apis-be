using Newtonsoft.Json;
using SelfService.Domain.DTO;
using SelfService.Domain.Lookup.EMS;
using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class GetJobApplicationDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }
        [JsonProperty("reqOrder")]
        public string RequestOrder { get; set; }
        //Employee Info
        [JsonProperty("empNameEn")]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("empNameAr")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("jobTitEn")]
        public string JobTitleEn { get; set; }
        [JsonProperty("jobTitAr")]
        public string JobTitleAr { get; set; }
        [JsonProperty("departEn")]
        public string DepartmentEn { get; set; }
        [JsonProperty("departAr")]
        public string DepartmentAr { get; set; }
        [JsonProperty("phone")]
        public string Phone { get; set; }
        [JsonProperty("photo")]
        public string Photo { get; set; }
        [JsonProperty("email")]
        public string Email { get; set; }
        [JsonProperty("jobCode")]
        public string JobCode { get; set; }
        [JsonProperty("experience")]
        public string Experience { get; set; }
        [JsonProperty("jobGrade")]
        public string JobGrade { get; set; }
        [JsonProperty("sectorEn")]
        public string SectorEn { get; set; }
        [JsonProperty("sectorAr")]
        public string SectorAr { get; set; }
        [JsonProperty("generalDepartEn")]
        public string GeneralDepartmentEn { get; set; }
        [JsonProperty("generalDepartAr")]
        public string GeneralDepartmentAr { get; set; }
        [JsonProperty("major")]
        public string Major { get; set; }//Specialization
        [JsonProperty("qualific")]
        public string Qualification { get; set; }
        [JsonProperty("linkedInLink")]
        public string LinkedInLink { get; set; }
        [JsonProperty("competency")]
        public List<CompetencyDto> Competency { get; set; } //instead of skills
        public List<AttachmentDto> Attachments { get; set; }
        public List<GetRelativesDeclarationDto> RelativesDeclarations { get; set; }
    }

    public class GetRelativesDeclarationDto
    {
        [JsonProperty("empName")]
        public string EmployeeName { get; set; }
        [JsonProperty("jobTit")]
        public string JobTitle { get; set; }
        [JsonProperty("relatRelationName")]
        public string RelativeRelationshipName { get; set; }
        [JsonProperty("depart")]
        public string Department { get; set; }
        [JsonProperty("loc")]
        public string Location { get; set; }
    }
}
