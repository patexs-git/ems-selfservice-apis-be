using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Newtonsoft.Json;
using SelfService.Domain.Lookup.EMS;
using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.EmployeeProfileService.Dto
{
    public class GetEmployeeProfileDto
    {
        public Guid Id { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeEmail { get; set; }
        public string EmployeeNameAr { get; set; }
        public string EmployeeNameEn { get; set; }
        public DateTime HiringDate { get; set; }
        public List<CompetencyDto> Competency { get; set; }
        [JsonProperty("JobfamilyId")]
        public int? JobfamilyCode { get; set; }
        [JsonProperty("JobfamilyEN")]
        public string JobfamilyEN { get; set; }
        [JsonProperty("JobfamilyAR")]
        public string JobfamilyAR { get; set; }
        public int Yearsofexperience { get; set; }
        public int EducationLevelId { get; set; }
        [JsonProperty("education")]
        public Educations Education { get; set; }
        [JsonProperty("SectorId")]
        public int? SectorCode { get; set; }
        [JsonProperty("SectorEN")]
        public string SectorEN { get; set; }
        [JsonProperty("SectorAR")]
        public string SectorAR { get; set; }
        [JsonProperty("GeneralDepartmentId")]
        public int? GeneralDepartmentCode { get; set; }
        public string GeneralDepartmentEN { get; set; }
        public string GeneralDepartmentAR { get; set; }
        [JsonProperty("DepartmentId")]
        public int? DepartmentCode { get; set; }
        public string DepartmentEN { get; set; }
        public string DepartmentAR { get; set; }
        [JsonProperty("DevisionId")]
        public int? DevisionCode { get; set; }
        [JsonProperty("DevisionIdEN")]
        public string DevisionEN { get; set; }
        [JsonProperty("DevisionIdAR")]
        public string DevisionAR { get; set; }
        [JsonProperty("SectionId")]
        public int? SectionCode { get; set; }
        public string SectionEN { get; set; }
        public string SectionAR { get; set; }
        [JsonProperty("UnitId")]
        public int? UnitCode { get; set; }
        public string UnitEN { get; set; }
        public string UnitAR { get; set; }
        public string JobCode { get; set; }
        [JsonProperty("JobTitleId")]
        public string PositionCode { get; set; }
        [JsonProperty("JobTitleEn")]
        public string PositionNameEn { get; set; }
        [JsonProperty("JobTitleAr")]
        public string PositionNameAr { get; set; }
        [JsonProperty("PayGradeCode")]
        public string JobGrade { get; set; }
        public string Major { get; set; }
        public string Qualification { get; set; }
        [JsonProperty("LocationId")]
        public string LocationCode { get; set; }
        public string LocationEn { get; set; }
        public string LocationAr { get; set; }
        public List<Certificate> Certificate { get; set; }
        public string GenderEn { get; set; }
        public string GenderAr { get; set; }
        [JsonProperty("NationalityId")]
        public string NationalityCode { get; set; }
        public string NationalityEn { get; set; }
        public string NationalityAr { get; set; }
        public string Phone { get; set; }
    }
}
