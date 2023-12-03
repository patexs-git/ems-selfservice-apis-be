using Newtonsoft.Json;
using SelfService.Domain.Lookup.EMS;
using SelfService.Entities.Enum;
using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.JobInternal.DTO
{
    public class GetJobVacancyDto
    {
        public Guid Id { get; set; }
        public string RequestOrder { get; set; }
        public bool? Assessment { get; set; }
        public bool? Interview { get; set; }
        public string Code { get; set; }
        [JsonProperty("title")]
        public string JobTitleClassification { get; set; }
        public DateTime StartDate { get; set; }
        public string Company { get; set; }
        public List<CompetencyDto> Competency { get; set; }
        public string JobfamilyEN { get; set; }
        public string JobfamilyAR { get; set; }
        public int Yearsofexperience { get; set; }
        [JsonProperty("Education")]
        public List<EducationAndExperience> Education { get; set; }
        public string JobStatusEn { get; set; }//++
        public string JobStatusAr { get; set; }//++
        public string Incumbent { get; set; }
        public string JobTitleEN { get; set; }
        public string JobTitleAR { get; set; }
        public string Employeeclass { get; set; }
        public int RegularOrTemporary { get; set; }
        public int Grade { get; set; }
        public bool ToBeRecruited { get; set; }
        public string SectorEN { get; set; }
        public string SectorAR { get; set; }
        public string GeneralDepartmentEN { get; set; }
        public string GeneralDepartmentAR { get; set; }
        public string DepartmentEN { get; set; }
        public string DepartmentAR { get; set; }
        public string DevisionIdEN { get; set; }
        public string DevisionIdAR { get; set; }
        public string SectionEN { get; set; }
        public string SectionAR { get; set; }
        public string UnitEN { get; set; }
        public string UnitAR { get; set; }
        public string LocationAR { get; set; }
        public string LocationEN { get; set; }
        public string Costcentre { get; set; }
        public bool MultipleIncumbentAllowed { get; set; }
        public bool BudgetedPosition { get; set; }
        public string PositionCriticality { get; set; }
        public int StandardWeeklyHours { get; set; }
        public int CriticalityScore { get; set; }
        public string JobRequisition { get; set; }
        public string Notes { get; set; }
        public string Hirelevelposition { get; set; }
        public string Minsalary { get; set; }
        public string Maxsalary { get; set; }
        public RecruiterMode RecruiterMode { get; set; }
        public DateTime? EffictiveDate { get; set; }
        [JsonProperty("discription")]
        public string Discription { get; set; }
       
        [JsonProperty("statusEn")]
        public string StatusEn { get; set; }
        [JsonProperty("statusAr")]
        public string StatusAr { get; set; }
        [JsonProperty("statusCode")]
        public string StatusCode { get; set; }

        [JsonProperty("divisionCode")]
        public string DevisionCode { get; set; }
        [JsonProperty("divisionEn")]
        public string DevisionEN { get; set; }
        [JsonProperty("divisionAr")]
        public string DevisionAR { get; set; }
        [JsonProperty("educationLevelId")]
        public string HireLevelPosition { get; set; }
        [JsonProperty("employeeClassCode")]
        public string EmployeeClassCode { get; set; }
        [JsonProperty("employeeClassEn")]
        public string EmployeeclassDescEn { get; set; }
        [JsonProperty("employeeClassAr")]
        public string EmployeeclassDescAr { get; set; }
        [JsonProperty("remarkComment")]
        public string RemarkComment_More { get; set; }
        [JsonProperty("effectiveStatus")]
        public string EffectiveStatus { get; set; }
        [JsonProperty("costcentreEn")]
        public string CostcentreNameEn { get; set; }
        [JsonProperty("costcentreAr")]
        public string CostcentreNameAr { get; set; }
        [JsonProperty("hireLevelPositionEn")]
        public string HireLevelPositionEn { get; set; }
        [JsonProperty("hireLevelPositionAr")]
        public string HireLevelPositionAr { get; set; }
    }
}
