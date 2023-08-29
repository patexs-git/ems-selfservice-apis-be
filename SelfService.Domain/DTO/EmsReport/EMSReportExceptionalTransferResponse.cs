using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmsReport
{
    public class EMSReportExceptionalTransferResponse
    {
        [JsonProperty("requestId")]
        public Guid? RequestId { get; set; }
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }
        [JsonProperty("requestDate")]
        public DateTime? RequestDate { get; set; }
        [JsonProperty("pendingOnRoleEn")]
        public string PendingOnRoleEn { get; set; }
        [JsonProperty("pendingOnRoleAr")]
        public string PendingOnRoleAr { get; set; }
        [JsonProperty("requestStatusId")]
        public int? statusId { get; set; }
        [JsonProperty("requestStatusEn")]
        public string statusEn { get; set; }
        [JsonProperty("requestStatusAr")]
        public string statusAr { get; set; }
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
        [JsonProperty("employeeName")]
        public string EmployeeName { get; set; }
        [JsonProperty("enrollDate")]
        public DateTime? EnrollDate { get; set; }
        [JsonProperty("currSectorId")]
        public string CurrentSectorId { get; set; }
        [JsonProperty("currSectorEn")]
        public string CurrentSectorEn { get; set; }
        [JsonProperty("currSectorAr")]
        public string CurrentSectorAr { get; set; }
        [JsonProperty("currGeneralDeptEn")]
        public string CurrentGeneralDepartmentEn { get; set; }
        [JsonProperty("currGeneralDeptAr")]
        public string CurrentGeneralDepartmentAr { get; set; }
        [JsonProperty("currLocId")]
        public string CurrentLocationId { get; set; }
        [JsonProperty("currLocEn")]
        public string CurrentLocationEn { get; set; }
        [JsonProperty("currLocAr")]
        public string CurrentLocationAr { get; set; }
        [JsonProperty("currLineManager")]
        public string CurrentLineManager { get; set; }
        [JsonProperty("currJobCode")]
        public string CurrentJobCode { get; set; }
        [JsonProperty("currJobTitle")]
        public string CurrentJobTitle { get; set; }
        [JsonProperty("futureSectorEn")]
        public string FutureSectorEn { get; set; }
        [JsonProperty("futureSectorAr")]
        public string FutureSectorAr { get; set; }
        [JsonProperty("futureGeneralDeptEn")]
        public string FutureGeneralDepartmentEn { get; set; }
        [JsonProperty("futureGeneralDeptAr")]
        public string FutureGeneralDepartmentAr { get; set; }
        [JsonProperty("futureLocId")]
        public string FutureLocationId { get; set; }
        [JsonProperty("futureLocEn")]
        public string FutureLocationEn { get; set; }
        [JsonProperty("futureLocAr")]
        public string FutureLocationAr { get; set; }
        [JsonProperty("movingDate")]
        public DateTime? MovingDate { get; set; }
        [JsonProperty("just")]
        public string Justification { get; set; }
        [JsonProperty("RequesterLastUpdateDate")]
        public DateTime? RequesterLastUpdateDate { get; set; }
        [JsonProperty("hrbpActionAr")]
        public string HrbpActionAr { get; set; }
        [JsonProperty("hrbpActionEn")]
        public string HrbpActionEn { get; set; }
        [JsonProperty("hrbpActionNote")]
        public string HrbpActionNote { get; set; }
        [JsonProperty("hrbpActionDate")]
        public DateTime? HrbpActionDate { get; set; }
        [JsonProperty("hrbpDirectorActionAr")]
        public string HrbpDirectorActionAr { get; set; }
        [JsonProperty("hrbpDirectorActionEn")]
        public string HrbpDirectorActionEn { get; set; }
        [JsonProperty("hrbpDirectorActionNote")]
        public string HrbpDirectorActionNote { get; set; }
        [JsonProperty("hrbpDirectorActionDate")]
        public DateTime? HrbpDirectorActionDate { get; set; }
        [JsonProperty("gMOfHiringActionAr")]
        public string GMOfHiringActionAr { get; set; }
        [JsonProperty("gMOfHiringActionEn")]
        public string GMOfHiringActionEn { get; set; }
        [JsonProperty("gMOfHiringActionNote")]
        public string GMOfHiringActionNote { get; set; }
        [JsonProperty("gMOfHiringActionDate")]
        public DateTime? GMOfHiringActionDate { get; set; }
        [JsonProperty("odTeamActionAr")]
        public string OdTeamActionAr { get; set; }
        [JsonProperty("odTeamActionEn")]
        public string OdTeamActionEn { get; set; }
        [JsonProperty("odTeamActionNote")]
        public string OdTeamActionNote { get; set; }
        [JsonProperty("odTeamActionDate")]
        public DateTime? OdTeamActionDate { get; set; }
        [JsonProperty("odDirectorActionAr")]
        public string OdDirectorActionAr { get; set; }
        [JsonProperty("odDirectorActionEn")]
        public string OdDirectorActionEn { get; set; }
        [JsonProperty("odDirectorActionNote")]
        public string OdDirectorActionNote { get; set; }
        [JsonProperty("odDirectorActionDate")]
        public DateTime? OdDirectorActionDate { get; set; }
        [JsonProperty("compensationTeamActionAr")]
        public string CompensationTeamActionAr { get; set; }
        [JsonProperty("compensationTeamActionEn")]
        public string CompensationTeamActionEn { get; set; }
        [JsonProperty("compensationTeamActionNote")]
        public string CompensationTeamActionNote { get; set; }
        [JsonProperty("compensationTeamActionDate")]
        public DateTime? CompensationTeamActionDate { get; set; }
        [JsonProperty("compensationDirectorActionAr")]
        public string CompensationDirectorActionAr { get; set; }
        [JsonProperty("compensationDirectorActionEn")]
        public string CompensationDirectorActionEn { get; set; }
        [JsonProperty("compensationDirectorActionNote")]
        public string CompensationDirectorActionNote { get; set; }
        [JsonProperty("compensationDirectorActionDate")]
        public DateTime? CompensationDirectorActionDate { get; set; }
        [JsonProperty("viceDeputyGovernorOfCurrSectorActionAr")]
        public string ViceDeputyGovernorOfCurrSectorActionAr { get; set; }
        [JsonProperty("viceDeputyGovernorOfCurrSectorActionEn")]
        public string ViceDeputyGovernorOfCurrSectorActionEn { get; set; }
        [JsonProperty("viceDeputyGovernorOfCurrSectorActionNote")]
        public string ViceDeputyGovernorOfCurrSectorActionNote { get; set; }
        [JsonProperty("viceDeputyGovernorOfCurrSectorActionDate")]
        public DateTime? ViceDeputyGovernorOfCurrSectorActionDate { get; set; }
        [JsonProperty("viceDeputyGovernorOfFutureSectorActionAr")]
        public string ViceDeputyGovernorOfFutureSectorActionAr { get; set; }
        [JsonProperty("viceDeputyGovernorOfFutureSectorActionEn")]
        public string ViceDeputyGovernorOfFutureSectorActionEn { get; set; }
        [JsonProperty("viceDeputyGovernorOfFutureSectorActionNote")]
        public string ViceDeputyGovernorOfFutureSectorActionNote { get; set; }
        [JsonProperty("viceDeputyGovernorOfFutureSectorActionDate")]
        public DateTime? ViceDeputyGovernorOfFutureSectorActionDate { get; set; }
        [JsonProperty("deputyGovernorOfHCActionEn")]
        public string DeputyGovernorOfHCActionEn { get; set; }
        [JsonProperty("deputyGovernorOfHCActionAr")]
        public string DeputyGovernorOfHCActionAr { get; set; }
        [JsonProperty("deputyGovernorOfHCActionNote")]
        public string DeputyGovernorOfHCActionNote { get; set; }
        [JsonProperty("deputyGovernorOfHCActionDate")]
        public DateTime? DeputyGovernorOfHCActionDate { get; set; }
        [JsonProperty("governorOfHCActionEn")]
        public string GovernorOfHCActionEn { get; set; }
        [JsonProperty("governorOfHCActionAr")]
        public string GovernorOfHCActionAr { get; set; }
        [JsonProperty("governorOfHCActionNote")]
        public string GovernorOfHCActionNote { get; set; }
        [JsonProperty("governorOfHCActionDate")]
        public DateTime? GovernorOfHCActionDate { get; set; }
    }
}
