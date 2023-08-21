using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSRotationExtensionRequestsDashboard : Entity
    {
        public string RequestOrder { get; set; }
        public DateTime? RequestDate { get; set; }
        public string PendingOnRoleEn { get; set; }
        public string PendingOnRoleAr { get; set; }
        public int StatusId { get; set; }
        public string StatusEn { get; set; }
        public string StatusAr { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public bool? IsDeleted { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? EnrollDate { get; set; }
        public string CurrentSectorId { get; set; }
        public string CurrentSectorEn { get; set; }
        public string CurrentSectorAr { get; set; }
        public string CurrentGeneralDepartmentEn { get; set; }
        public string CurrentGeneralDepartmentAr { get; set; }
        public string CurrentLocationId { get; set; }
        public string CurrentLocationEn { get; set; }
        public string CurrentLocationAr { get; set; }
        public string CurrentLineManager { get; set; }
        public string CurrentJobCode { get; set; }
        public string CurrentJobNameEn { get; set;}
        public string CurrentJobNameAr { get; set;}
        public string CurrentGradeId { get; set;}
        public string CurrentGradeEn { get; set;}
        public string CurrentGradeAr { get; set;}
        public DateTime? ExtensionDate { get; set; }
        public string Justification { get; set; }
        public DateTime? RequesterLastUpdateDate { get; set; }
        public string SecondManagerActionEn { get; set; }
        public string SecondManagerActionAr { get; set; }
        public DateTime? SecondManagerActionDate { get; set; }
        public string SecondManagerNote { get; set; }
        public string GMOfBUActionAr { get; set; }
        public string GMOfBUActionEn { get; set; }
        public string GMOfBUActionNote { get; set; }
        public DateTime? GMOfBUActionDate { get; set; }
        public string OdTeamActionAr { get; set; }
        public string OdTeamActionEn { get; set; }
        public string OdTeamActionNote { get; set; }
        public DateTime? OdTeamActionDate { get; set; }
        public string OdDirectorActionAr { get; set; }
        public string OdDirectorActionEn { get; set; }
        public string OdDirectorActionNote { get; set; }
        public DateTime? OdDirectorActionDate { get; set; }
        public string HrbpActionAr { get; set; }
        public string HrbpActionEn { get; set; }
        public string HrbpActionNote { get; set; }
        public DateTime? HrbpActionDate { get; set; }
        public string HrbpDirectorActionAr { get; set; }
        public string HrbpDirectorActionEn { get; set; }
        public string HrbpDirectorActionNote { get; set; }
        public DateTime? HrbpDirectorActionDate { get; set; }
        public string CompensationTeamActionAr { get; set; }
        public string CompensationTeamActionEn { get; set; }
        public string CompensationTeamActionNote { get; set; }
        public DateTime? CompensationTeamActionDate { get; set; }
        public string CompensationDirectorActionAr { get; set; }
        public string CompensationDirectorActionEn { get; set; }
        public string CompensationDirectorActionNote { get; set; }
        public DateTime? CompensationDirectorActionDate { get; set; }
        public string CurrentDeputyGovernorOfBUActionAr { get; set; }
        public string CurrentDeputyGovernorOfBUActionEn { get; set; }
        public string CurrentDeputyGovernorOfBUActionNote { get; set; }
        public DateTime? CurrentDeputyGovernorOfBUActionDate { get; set; }
        public string DeputyGovernorOfHCActionAr { get; set; }
        public string DeputyGovernorOfHCActionEn { get; set; }
        public string DeputyGovernorOfHCActionNote { get; set; }
        public DateTime? DeputyGovernorOfHCActionDate { get; set; }
        public string GovernorActionEn { get; set; }
        public string GovernorActionAr { get; set; }
        public string GovernorActionNote { get; set; }
        public DateTime? GovernorActionDate { get; set; }
        public Guid? RequestId { get; set; }
        public virtual Request Requests { get; set; }
    }
}
