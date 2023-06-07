using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class JobApplication : Entity
    {
        public string JobCode { get; set; }
        public string JobTitleEn { get; set; }
        public string JobTitleAr { get; set; }
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        public string ManagerEmail { get; set; }
        public string ManagerNameEn { get; set; }
        public string ManagerNameAr { get; set; }
        public string JobGrade { get; set; }
        public string Experience { get; set; }
        public string Competency { get; set; }
        public string Major { get; set; }//Specialization
        public string Qualification { get; set; }
        public bool HasRelatives { get; set; }
        public string LinkedInLink { get; set; }
        public string Attachments { get; set; }//as json
        public string EmployeeCode { get; set; }

        //Related Props 
        //Levels
        public string LocationId { get; set; }
        public string LocationEn { get; set; }
        public string LocationAr { get; set; }
        // Current level 1
        public string SectorId { get; set; }
        public string SectorEn { get; set; }
        public string SectorAr { get; set; }
        // Current level 2
        public string GeneralDepartmentId { get; set; }
        public string GeneralDepartmentEn { get; set; }
        public string GeneralDepartmentAr { get; set; }
        // Current level 3
        public string DepartmentId { get; set; }
        public string DepartmentEn { get; set; }
        public string DepartmentAr { get; set; }
        // Current level 4
        public string DevisionId { get; set; }
        public string DevisionIdEn { get; set; }
        public string DevisionIdAr { get; set; }
        // Current level 5
        public string SectionId { get; set; }
        public string SectionEn { get; set; }
        public string SectionAr { get; set; }
        // Current level 6
        public string UnitId { get; set; }
        public string UnitEn { get; set; }
        public string UnitAr { get; set; }
        //---------

        //Recruiter Step
        public double? InternalJobScoring { get; set; }//updated from bpm
        public double? SpecialCaseScoring { get; set; }//updated from bpm
        public double? TieBreakScoring { get; set; }//updated from bpm
        public string RecruiterReasoneForNotChoosing { get; set; }
        public bool? IsRecruiterSelected { get; set; }
        public double? ProfileMatchingResult { get; set; }
        public double? InterviewResult { get; set; }
        public bool? IsAssessmentDone { get; set; }
        public double? AssessmentResult { get; set; }

        //Hiring Manager Step
        public int? Rank { get; set; }
        public int? NewRank { get; set; }
        public string ReasonForChangingRank { get; set; }

        //Others Props
        public string RequestOrder { get; set; }
        public string JobVacancyRequestOrder { get; set; }

        public int? SlaStatusId { get; set; }
        public string SlaStatusEn { get; set; }
        public string SlaStatusAr { get; set; }
        public string SlaStatusCode { get; set; }

        public bool IsWithdrawal { get; set; }
        public string RejectionReason { get; set; }

        public DateTime? HandoverDate { get; set; }
        public string RejectedByNameEn { get; set; }
        public string RejectedByNameAr { get; set; }
        public bool? IsApplicationAccepted { get; set; }

        public string SecurityForm { get; set; }
        public bool? IsClear { get; set; }

        //Navigation
        public Guid? RequestId { get; set; }
        public virtual Request Request { get; set; }

        public int? RequestStatusId { get; set; }
        public virtual RequestStatus RequestStatus { get; set; }

        public Guid? RequestPendingOnId { get; set; }
        public virtual RequestPendingOn RequestPendingOn { get; set; }

        public Guid JobVacancyId { get; set; }
        public virtual JobVacancy JobVacancy { get; set; }

        public Guid EmployeeProfileId { get; set; }
        public virtual EmployeeProfile EmployeeProfile { get; set; }

        public virtual ICollection<RelativesDeclaration> RelativesDeclarations { get; set; } = new Collection<RelativesDeclaration>();

        public virtual JobApplicationInterview JobApplicationInterview { get; set; }

        public virtual JobApplicationCompensationData JobApplicationCompensationData { get; set; }

        public virtual ICollection<JobApplicationInterviewQuestionsResult> JobApplicationInterviewResults { get; set; }
        public virtual ICollection<JobApplicationAssessmentResult> JobApplicationAssessmentResults { get; set; }

        //IAudited
        public string CreatedByUserId { get; set; }
        public string CreatedByNameEn { get; set; }
        public string CreatedByNameAr { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string ModifiedByUserId { get; set; }
        public DateTime? ModifiedDate { get; set; }
      public string CurrentTaskAssigneeNameEn { get; set; }
      public string CurrentTaskAssigneeNameAr { get; set; }
      public string CurrentTaskAssigneeUserId { get; set; }

    }
}
