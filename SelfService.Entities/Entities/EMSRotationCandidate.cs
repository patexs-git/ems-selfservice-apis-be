using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSRotationCandidate : Entity
    {
        public string RequestOrder { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        public string PositionCode { get; set; }
        public string PositionTitleAr { get; set; }
        public string PositionTitleEn { get; set; }
        public string ManagerId { get; set; }
        public string ManagerNameAr { get; set; }
        public string ManagerNameEn { get; set; }
        public string JobCode { get; set; }
        public string JobTitleAr { get; set; }
        public string JobTitleEn { get; set; }
        public string LocationId { get; set; }
        public string LocationAr { get; set; }
        public string LocationEn { get; set; }
        public string SectorId { get; set; }
        public string SectorAr { get; set; }
        public string SectorEn { get; set; }
        public string GeneralDepartmentId { get; set; }
        public string GeneralDepartmentAr { get; set; }
        public string GeneralDepartmentEn { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentAr { get; set; }
        public string DepartmentEn { get; set; }
        public string DevisionId { get; set; }
        public string DevisionAr { get; set; }
        public string DevisionEn { get; set; }
        public string SectionId { get; set; }
        public string SectionAr { get; set; }
        public string SectionEn { get; set; }
        public string UnitId { get; set; }
        public string UnitAr { get; set; }
        public string UnitEn { get; set; }
        public string Grade { get; set; }
        public string CategoryAr { get; set; }
        public string CategoryEn { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Experience { get; set; }
        public bool IsPreferredLocation { get; set; }

        public float? MobilityScore { get; set; }
        public float? SpecialCaseScore { get; set; }
        public float? SeizureScore { get; set; }

        public string CompensationFocalPoint { get; set; }
        public string HRBPFocalPoint { get; set; }

        public string CurrentCompensationData { get; set; }
        public float CurrentTotalSalary { get; set; }

        public Guid EMSRotationRequestId { get; set; }
        public virtual EMSRotationRequest EMSRotationRequest { get; set; }

        public virtual EMSRotationCandidateDestination EMSRotationCandidateDestination { get; set; }
    }
}
