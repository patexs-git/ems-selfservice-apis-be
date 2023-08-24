using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class EMSExceptionTransferRequestsDashboard : Entity
    {
        public string RequestOrder { get; set; }
        //public DateTime? RequestDate { get; set; }
        public string PendingOnRoleEn { get; set; }
        public string PendingOnRoleAr { get; set; }
        public int? statusId { get; set; }
        public string statusEn { get; set; }
        public string statusAr { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public bool? IsDeleted { get; set; }
        public bool? FinanicalImpact { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? EnrollDate { get; set; }
        public string GradeAr { get; set; }
        public string GradeEn { get; set; }
        public string CurrentSectorId { get; set; }
        public string CurrentSectorEn { get; set; }
        public string CurrentSectorAr { get; set; }
        public string CurrentGeneralDepartmentEn { get; set; }
        public string CurrentGeneralDepartmentAr { get; set; }
        public string CurrentLocationId { get; set; }
        public string CurrentLocationEn { get; set; }
        public string CurrentLocationAr { get; set; }
        public string CurrentLineManager { get; set; } // Job Id
        public string CurrentJobCode { get; set; }
        public string CurrentJobTitle { get; set; }
        public string FutureSectorId { get; set; }
        public string FutureSectorEn { get; set; }
        public string FutureSectorAr { get; set; }
        public string FutureGeneralDepartmentEn { get; set; }
        public string FutureGeneralDepartmentAr { get; set; }
        public string FutureLocationId { get; set; }
        public string FutureLocationEn { get; set; }
        public string FutureLocationAr { get; set; }
        public string FutureJobCode { get; set; }
        public string FutureJobTitleEn { get; set; }
        public string FutureJobTitleAr { get; set; }
        public DateTime? MovingDate { get; set; }
        public string Justification { get; set; }
        public DateTime? RequesterLastUpdateDate { get; set; }
        public string RequesterManagerActionEn { get; set; }
        public string RequesterManagerActionAr { get; set; }
        public DateTime? RequesterManagerActionDate { get; set; }
        public string RequesterManagerActionNote { get; set; }

        public string HrbpActionAr { get; set; }
        public string HrbpActionEn { get; set; }
        public string HrbpActionNote { get; set; }
        public DateTime? HrbpActionDate { get; set; }
        public string HrbpDirectorActionAr { get; set; }
        public string HrbpDirectorActionEn { get; set; }
        public string HrbpDirectorActionNote { get; set; }
        public DateTime? HrbpDirectorActionDate { get; set; }
        public string GMOfHiringActionAr { get; set; }
        public string GMOfHiringActionEn { get; set; }
        public string GMOfHiringActionNote { get; set; }
        public DateTime? GMOfHiringActionDate { get; set; }
        public string OdTeamActionAr { get; set; }
        public string OdTeamActionEn { get; set; }
        public string OdTeamActionNote { get; set; }
        public DateTime? OdTeamActionDate { get; set; }
        public string OdDirectorActionAr { get; set; }
        public string OdDirectorActionEn { get; set; }
        public string OdDirectorActionNote { get; set; }
        public DateTime? OdDirectorActionDate { get; set; }
        public string CompensationTeamActionAr { get; set; }
        public string CompensationTeamActionEn { get; set; }
        public string CompensationTeamActionNote { get; set; }
        public DateTime? CompensationTeamActionDate { get; set; }
        public string CompensationDirectorActionAr { get; set; }
        public string CompensationDirectorActionEn { get; set; }
        public string CompensationDirectorActionNote { get; set; }
        public DateTime? CompensationDirectorActionDate { get; set; }
        public string ViceDeputyGovernorOfCurrSectorActionAr { get; set; }
        public string ViceDeputyGovernorOfCurrSectorActionEn { get; set; }
        public string ViceDeputyGovernorOfCurrSectorActionNote { get; set; }
        public DateTime? ViceDeputyGovernorOfCurrSectorActionDate { get; set; }
        public string ViceDeputyGovernorOfFutureSectorActionAr { get; set; }
        public string ViceDeputyGovernorOfFutureSectorActionEn { get; set; }
        public string ViceDeputyGovernorOfFutureSectorActionNote { get; set; }
        public DateTime? ViceDeputyGovernorOfFutureSectorActionDate { get; set; }
        public string DeputyGovernorOfHCActionEn { get; set; }
        public string DeputyGovernorOfHCActionAr { get; set; }
        public string DeputyGovernorOfHCActionNote { get; set; }
        public DateTime? DeputyGovernorOfHCActionDate { get; set; }
        public string GovernorOfHCActionEn { get; set; }
        public string GovernorOfHCActionAr { get; set; }
        public string GovernorOfHCActionNote { get; set; }
        public DateTime? GovernorOfHCActionDate { get; set; }

        public Guid? RequestId { get; set; }
        public virtual Request Requests { get; set; }
    }
}
