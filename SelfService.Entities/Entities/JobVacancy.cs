using SelfService.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class JobVacancy : Entity, IAudited
    {
        public string Code { get; set; }//code of position not job code
        public string PositionNameAr { get; set; }
        public string PositionNameEn { get; set; }
        public DateTime? StartDate { get; set; }
        public string Company { get; set; }
        public string Competency { get; set; }
        public string JobfamilyCode { get; set; }
        public string JobfamilyEN { get; set; }
        public string JobfamilyAR { get; set; }
        public int? PostingStatusId { get; set; }
        public string PostingStatusEN { get; set; }
        public string PostingStatusAR { get; set; }
        public string SlaStatusCode { get; set; }
        public string SlaStatusEN { get; set; }
        public string SlaStatusAR { get; set; }
        public string Educations { get; set; }
        public string Incumbent { get; set; }
        public string JobCode { get; set; }
        public string JobTitleEN { get; set; }
        public string JobTitleAR { get; set; }
        public string EmployeeClassCode { get; set; }
        public string EmployeeclassDescEn { get; set; }
        public string EmployeeclassDescAr { get; set; }
        public string PayGradCode { get; set; }
        public string FTE { get; set; }
        public bool? ToBeRecruited { get; set; }
        public string SectorCode { get; set; }
        public string SectorEN { get; set; }
        public string SectorAR { get; set; }
        public string SectorType { get; set; }
        public string GeneralDepartmentCode { get; set; }
        public string GeneralDepartmentEN { get; set; }
        public string GeneralDepartmentAR { get; set; }
        public string GeneralDepartmentType { get; set; }
        public string DepartmentCode { get; set; }
        public string DepartmentEN { get; set; }
        public string DepartmentAR { get; set; }
        public string DepartmentType { get; set; }
        public string DevisionCode { get; set; }
        public string DevisionEN { get; set; }
        public string DevisionAR { get; set; }
        public string DevisionType { get; set; }
        public string SectionCode { get; set; }
        public string SectionEN { get; set; }
        public string SectionAR { get; set; }
        public string SectionType { get; set; }
        public string UnitCode { get; set; }
        public string UnitEN { get; set; }
        public string UnitAR { get; set; }
        public string UnitType { get; set; }
        public string Costcentre { get; set; }
        public bool? MultipleIncumbentAllowed { get; set; }
        public bool? BudgetedPosition { get; set; }
        public string PositionCriticality { get; set; }
        public int? StandardWeeklyHours { get; set; }
        public int? CriticalityScore { get; set; }
        public string Notes { get; set; }
        public string HireLevelPosition { get; set; }
        public int? RegularOrTemporary { get; set; }
        public string Comment { get; set; }
        public string Discription { get; set; }
        public string HRBCode { get; set; }
        public string HRBPEmail { get; set; }
        public string HRBFullNameEn { get; set; }
        public string HRBFullNameAr { get; set; }
        public string HiringMangerCode { get; set; }
        public string HiringMangerEmail { get; set; }
        public string HiringMangerFullNameEn { get; set; }
        public string HiringMangerFullNameAr { get; set; }
        public string LocationCode { get; set; }
        public string LocationAR { get; set; }
        public string LocationEN { get; set; }
        public DateTime? StartDatePosting { get; set; }
        public DateTime? EndDatePosting { get; set; }
        public bool? Assessment { get; set; }
        public bool? Interview { get; set; }
        public string InterviewPanel { get; set; }
        public string Recruiter { get; set; }

        public string RecruiterNameEn { get; set; }
        public string RecruiterNameAr { get; set; }

        public DateTime? ClosingDate { get; set; }

        public string ReasonClose { get; set; }
        public Guid? RequestPendingOnId { get; set; }
        public virtual RequestPendingOn RequestPendingOn { get; set; }
        public int? RequestStatusId { get; set; }
        public virtual RequestStatus RequestStatus { get; set; }
        public string RequestOrder { get; set; }
        public Guid? RequestId { get; set; }
        public virtual Request Request { get; set; }
        public int? JobStatusId { get; set; }
        public virtual JobStatus JobStatus { get; set; }
        public Guid? ScoringEngineConfigurationsId { get; set; }
        public Guid? TieBreakCriteriaConfigurationsId { get; set; }
        public Guid? InterviewAssessmentWeightageConfigurationsId { get; set; }
        public Guid? GeneralSettingsConfigurationsId { get; set; }
        public Guid? InterviewEvaluationTemplateConfigurationsId { get; set; }
        public Guid? ParamAppliedDuringSmartMatchJobConfigurationsId { get; set; }
        public Guid? SmartJobMatchingNotificationsConfigurationsId { get; set; }
        public Guid? SLARequirementsConfigurationsId { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public string CreatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedById { get; set; }
        public string SecurityClearanceRequired { get; set; }
        public string EmploymentTypDescriptionEn { get; set; }
        public string EmploymentTypDescriptionAr { get; set; }
        public string JobTitleClassification { get; set; }
        public virtual ScoringEngineConfigurations ScoringEngineConfigurations { get; set; }
        public virtual TieBreakCriteriaConfigurations TieBreakCriteriaConfigurations { get; set; }
        public virtual InterviewAssessmentWeightageConfigurations InterviewAssessmentWeightageConfigurations { get; set; }
        public virtual GeneralSettingsConfigurations GeneralSettingsConfigurations { get; set; }
        public virtual InterviewEvaluationTemplateConfigurations InterviewEvaluationTemplateConfigurations { get; set; }
        public virtual ParamAppliedDuringSmartMatchJobConfigurations ParamAppliedDuringSmartMatchJobConfigurations { get; set; }
        public virtual SmartJobMatchingNotificationsConfigurations SmartJobMatchingNotificationsConfigurations { get; set; }
        public virtual SLARequirementsConfigurations SLARequirementsConfigurations { get; set; }
        public virtual ICollection<EmployeesJobVacancies> EmployeesJobVacancies { get; set; } = new Collection<EmployeesJobVacancies>();
        public virtual ICollection<JobApplication> JobApplications { get; set; } = new Collection<JobApplication>();

        public RecruiterMode RecruiterMode { get; set; }//To distinguish the recruiter current state
        public virtual ICollection<SmartMatchDailyNotification> SmartMatchDailyNotification { get; set; } = new Collection<SmartMatchDailyNotification>();
        public virtual ICollection<SmartMatchNotificationHistory> SmartMatchNotificationHistory { get; set; } = new Collection<SmartMatchNotificationHistory>();

        public DateTime? DateOfRelease_More { get; set; }
        public string RemarkComment_More { get; set; }
        public DateTime? LastUpdate_More { get; set; }
        public DateTime? EffictiveDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalYearsOfExperience { get; set; }
        public string CostcentreNameEn { get; set; }
        public string CostcentreNameAr { get; set; }
        public string HireLevelPositionEn { get; set; }
        public string HireLevelPositionAr { get; set; }
        public string EffectiveStatus { get; set; }
    }
}
