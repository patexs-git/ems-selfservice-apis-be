using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
   public class JobVacanciesResponse
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public DateTime StartDate { get; set; }
        public string Company { get; set; }
        public string Competency { get; set; }
        public int? JobfamilyId { get; set; }
        public string JobfamilyEN { get; set; }
        public string JobfamilyAR { get; set; }
        public int Yearsofexperience { get; set; }
        public int EducationLevelId { get; set; }
        public string EducationNameAR { get; set; }
        public string EducationNameEN { get; set; }
        public string Incumbent { get; set; }
        public int? JobTitleId { get; set; }
        public string JobTitleEN { get; set; }
        public string JobTitleAR { get; set; }
        public string Employeeclass { get; set; }
        public int Grade { get; set; }
        public string FTE { get; set; }
        public bool ToBeRecruited { get; set; }
        public int? SectorId { get; set; }
        public string SectorEN { get; set; }
        public string SectorAR { get; set; }
        public int? GeneralDepartmentId { get; set; }
        public string GeneralDepartmentEN { get; set; }
        public string GeneralDepartmentAR { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentEN { get; set; }
        public string DepartmentAR { get; set; }
        public int? DevisionId { get; set; }
        public string DevisionIdEN { get; set; }
        public string DevisionIdAR { get; set; }
        public int? SectionId { get; set; }
        public string SectionEN { get; set; }
        public string SectionAR { get; set; }
        public int? UnitId { get; set; }
        public string UnitEN { get; set; }
        public string UnitAR { get; set; }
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
        public int RegularOrTemporary { get; set; }
        public string Comment { get; set; }
        public string Discription { get; set; }
        public string HRBPEmail { get; set; }
        public string HiringMangerEmail { get; set; }
        public int? LocationId { get; set; }
        public string LocationAR { get; set; }
        public string LocationEN { get; set; }
        public DateTime? StartDatePosting { get; set; }
        public DateTime? EndDatePosting { get; set; }
        public bool? Assessment { get; set; }
        public bool? Interview { get; set; }
        public string InterviewPanel { get; set; }
        public string Recruiter { get; set; }
        public string ReasonClose { get; set; }
        public Guid? RequestPendingOnId { get; set; }
        public int? RequestStatusId { get; set; }
        public string RequestOrder { get; set; }
        public Guid? RequestId { get; set; }
        public int? JobStatusId { get; set; }
        public Guid ScoringEngineConfigurationsId { get; set; }
        public Guid TieBreakCriteriaConfigurationsId { get; set; }
        public Guid InterviewAssessmentWeightageConfigurationsId { get; set; }
        public Guid GeneralSettingsConfigurationsId { get; set; }
        public Guid InterviewEvaluationTemplateConfigurationsId { get; set; }
        public Guid ParamAppliedDuringSmartMatchJobConfigurationsId { get; set; }
        public Guid SmartJobMatchingNotificationsConfigurationsId { get; set; }
        public Guid SLARequirementsConfigurationsId { get; set; }

    }
}
