using Newtonsoft.Json;
using SelfService.Domain.DTO.SmartMatchDailyNotificationsDto;
using SelfService.Domain.Enum;
using SelfService.Domain.Lookup.EMS;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EMSFillVacancy
{
    public class FillVacancyDetailsDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public DateTime StartDate { get; set; }
        public string Company { get; set; }
        public List<CompetencyDto> Competency { get; set; }
        public int? JobfamilyId { get; set; }
        public string jobfamily { get; set; }
        public int Yearsofexperience { get; set; }
        public int EducationLevelId { get; set; }
        public List<EducationAndExperience> Educations { get; set; }
        public string Incumbent { get; set; }
        public int? JobTitleId { get; set; }
        public string JobTitle { get; set; }
        public string Employeeclass { get; set; }
        [JsonProperty("grade")]
        public int PayGradCode { get; set; }
        public string FTE { get; set; }
        public bool ToBeRecruited { get; set; }
        public string SectorCode { get; set; }
        [JsonProperty("level1")]
        public string Sector { get; set; }
        [JsonProperty("level1Type")]
        public string SectorType { get; set; }
        public string GeneralDepartmentCode { get; set; }
        [JsonProperty("level2")]
        public string GeneralDepartment { get; set; }
        [JsonProperty("level2Type")]
        public string GeneralDepartmentType { get; set; }
        [JsonProperty("level3Type")]
        public string DepartmentType { get; set; }
        public string DepartmentCode { get; set; }
        [JsonProperty("level3")]
        public string Department { get; set; }
        public string DevisionCode { get; set; }
        [JsonProperty("level4")]
        public string Devision { get; set; }
        [JsonProperty("level4Type")]

        public string DevisionType { get; set; }

        public string SectionCode { get; set; }
        [JsonProperty("level5")]
        public string Section { get; set; }
        [JsonProperty("level5Type")]

        public string SectionType { get; set; }

        public string UnitCode { get; set; }
        [JsonProperty("level6")]
        public string Unit { get; set; }
        [JsonProperty("level6Type")]

        public string UnitType { get; set; }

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
        public JobType RegularOrTemporary { get; set; }
        [JsonProperty("comment")]
        public string RemarkComment_More { get; set; }

        public string Discription { get; set; }

        public string HRBPEmail { get; set; }
        public string HiringMangerEmail { get; set; }

        public int? LocationId { get; set; }
        public string LocationAR { get; set; }
        public string LocationEN { get; set; }
        public DateTime StartDatePosting { get; set; }
        public DateTime EndDatePosting { get; set; }

        public bool Assessment { get; set; }
        public bool Interview { get; set; }

        public string InterviewPanel { get; set; }

        public string Recruiter { get; set; }

        public string ReasonClose { get; set; }

        public string Status { get; set; }

        public int? JobStatusId { get; set; }

        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
        public string JobTitleClassification { get; set; }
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
