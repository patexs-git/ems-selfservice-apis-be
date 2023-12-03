using Newtonsoft.Json;
using SelfService.Domain.Enum;
using SelfService.Domain.Lookup.EMS;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.JobInternal.DTO
{
    public class JobVacancyDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public DateTime StartDate { get; set; }
        public string Company { get; set; }
        public List<CompetencyDto> Competency { get; set; }
        public int? JobfamilyId { get; set; }
        public string jobfamily { get; set; }
        public decimal yearsofexperience { get; set; }
        public int EducationLevelId { get; set; }
        public List<EducationAndExperience> education { get; set; }
        public string Incumbent { get; set; }
        public int? JobTitleId { get; set; }
        public string JobTitle { get; set; }
        public string Employeeclass { get; set; }
        public int Grade { get; set; }
        public string FTE { get; set; }
        public bool ToBeRecruited { get; set; }
        public int? SectorId { get; set; }
        [JsonProperty("level1")] 
        public string Sector { get; set; }
        public int? GeneralDepartmentId { get; set; }
        [JsonProperty("level2")]
        public string GeneralDepartment { get; set; }
      
        public int? DepartmentId { get; set; }
        [JsonProperty("level3")]
        public string Department { get; set; }
        public int? DevisionId { get; set; }
        [JsonProperty("level4")]
        public string Devision { get; set; }

        public int? SectionId { get; set; }
        [JsonProperty("level5")]
        public string Section { get; set; }

        public int? UnitId { get; set; }
        [JsonProperty("level6")]
        public string Unit { get; set; }
       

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
        public string Comment { get; set; }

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
        public Guid? RequestPendingOnId { get; set; }

        public int? RequestStatusId { get; set; }

        public string Status { get; set; }

        public string RequestOrder { get; set; }
        public Guid? RequestId { get; set; }


        public int? JobStatusId { get; set; }
    
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }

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
