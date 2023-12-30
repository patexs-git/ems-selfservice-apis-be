using Newtonsoft.Json;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmsReport
{
    public class EMSReportFillVacancyResponse
    {
        [JsonProperty("reqOrder")]
        public string RequestOrder { get; set; }
        [JsonProperty("statusId")]
        public int? StatusId { get; set; }
        [JsonProperty("statusEn")]
        public string StatusEn { get; set; }
        [JsonProperty("statusAr")]
        public string StatusAr { get; set; }
        [JsonProperty("pendingOnRoleAr")]
        public string PendingOnRoleAr { get; set; }
        [JsonProperty("pendingOnRoleEn")]
        public string PendingOnRoleEn { get; set; }
        [JsonProperty("vacancyCode")]
        public string VacancyCode { get; set; }
        [JsonProperty("vacancyGrade")]
        public string VacancyGrade { get; set; }
        [JsonProperty("vacancyJobTitleCode")]
        public string VacancyJobTitleCode { get; set; }
        [JsonProperty("vacancyJobTitleEN")]
        public string VacancyJobTitleEN { get; set; }
        [JsonProperty("vacancyJobTitleAR")]
        public string VacancyJobTitleAR { get; set; }
        [JsonProperty("requestDate")]
        public DateTime? RequestDate { get; set; }
        [JsonProperty("requesterName")]
        public string RequesterName { get; set; }
        [JsonProperty("sectorCode")]
        public string SectorCode { get; set; }
        [JsonProperty("sectorEN")]
        public string SectorEN { get; set; }
        [JsonProperty("sectorAr")]
        public string SectorAR { get; set; }
        [JsonProperty("locationCode")]
        public string LocationCode { get; set; }
        [JsonProperty("locationAr")]
        public string LocationAR { get; set; }
        [JsonProperty("locationEn")]
        public string LocationEN { get; set; }
        [JsonProperty("hasFinancialImpact")]
        public bool? HasFinancialImpact { get; set; }
        [JsonProperty("futureManagerId")]
        public string FutureManagerId { get; set; }
        [JsonProperty("futureManagerName")]
        public string FutureManagerName { get; set; }
        [JsonProperty("effectiveDate")]
        public DateTime? EffectiveDate { get; set; }
        [JsonProperty("candidateStatusCode")]
        public int? CandidateStatusCode { get; set; }
        [JsonIgnore]
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        [JsonIgnore]
        public bool? IsDeleted { get; set; }


        [JsonProperty("employeeLocationCode")]
        public string EmployeeLocationCode { get; set; }
        [JsonProperty("employeeLocationAR")]
        public string EmployeeLocationAR { get; set; }
        [JsonProperty("employeeLocationEN")]
        public string EmployeeLocationEN { get; set; }
        [JsonProperty("employeeGrade")]
        public string EmployeeGrade { get; set; }
        [JsonProperty("employeeSectorId")]
        public string EmployeeSectorId { get; set; }
        [JsonProperty("employeeSectorAR")]
        public string EmployeeSectorAR { get; set; }
        [JsonProperty("employeeSectorEN")]
        public string EmployeeSectorEN { get; set; }


        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
        [JsonProperty("employeeNameEn")]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("employeeNameAr")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("employeeJobCode")]
        public string EmployeeJobCode { get; set; }
        [JsonProperty("employeeJobTitleEn")]
        public string EmployeeJobTitleEn { get; set; }
        [JsonProperty("employeeJobTitleAr")]
        public string EmployeeJobTitleAr { get; set; }
        [JsonProperty("employeeGeneralDepartmentEn")]
        public string EmployeeGeneralDepartmentEn { get; set; }
        [JsonProperty("employeeGeneralDepartmentAr")]
        public string EmployeeGeneralDepartmentAr { get; set; }
        [JsonProperty("employeeMobilityIndex")]
        public decimal? EmployeeMobilityIndex { get; set; }
        [JsonProperty("employeeSpecialCaseScore")]
        public decimal? EmployeeSpecialCaseScore { get; set; }
        [JsonProperty("employeeSeizureScore")]
        public decimal? EmployeeSeizureScore { get; set; }
        [JsonProperty("employeeTotalScore")]
        public decimal? EmployeeTotalScore { get; set; }
        [JsonProperty("reasonForNotSelecting")]
        public string ReasonForNotSelecting { get; set; }
        [JsonProperty("employeeTotalYearsOfExperience")]
        public decimal? EmployeeTotalYearsOfExperience { get; set; }
        [JsonProperty("employeeSpecialization")]
        public string EmployeeSpecialization { get; set; }
        [JsonProperty("employeeCompetencies")]
        public string EmployeeCompetencies { get; set; }
        [JsonProperty("employeeQualification")]
        public string EmployeeQualification { get; set; }


        [JsonProperty("MobilitySpecialistActionEn")]
        public string MobilitySpecialistActionEn { get; set; }
        [JsonProperty("MobilitySpecialistActionAr")]
        public string MobilitySpecialistActionAr { get; set; }
        [JsonProperty("MobilitySpecialistActionNote")]
        public string MobilitySpecialistActionNote { get; set; }
        [JsonProperty("MobilitySpecialistActionDate")]
        public DateTime? MobilitySpecialistActionDate { get; set; }

        [JsonProperty("MobilityDirectorActionEn")]
        public string MobilityDirectorActionEn { get; set; }
        [JsonProperty("MobilityDirectorActionAr")]
        public string MobilityDirectorActionAr { get; set; }
        [JsonProperty("MobilityDirectorActionNote")]
        public string MobilityDirectorActionNote { get; set; }
        [JsonProperty("MobilityDirectorActionDate")]
        public DateTime? MobilityDirectorActionDate { get; set; }

        [JsonProperty("hrbpActionAr")]
        public string HrbpActionAr { get; set; }
        [JsonProperty("hrbpActionEn")]
        public string HrbpActionEn { get; set; }
        [JsonProperty("hrbpActionNote")]
        public string HrbpActionNote { get; set; }
        [JsonProperty("hrbpActionDate")]
        public DateTime? HrbpActionDate { get; set; }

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

        [JsonProperty("gMOfTalentPerformanceActionAr")]
        public string GMOfTalentPerformanceActionActionAr { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionEn")]
        public string GMOfTalentPerformanceActionActionEn { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionNote")]
        public string GMOfTalentPerformanceActionActionNote { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionDate")]
        public DateTime? GMOfTalentPerformanceActionActionDate { get; set; }

        [JsonProperty("viceDeputyGovernorOfSectorActionAr")]
        public string ViceDeputyGovernorOfSectorActionAr { get; set; }
        [JsonProperty("viceDeputyGovernorOfSectorActionEn")]
        public string ViceDeputyGovernorOfSectorActionEn { get; set; }
        [JsonProperty("viceDeputyGovernorOfSectorActionDate")]
        public DateTime? ViceDeputyGovernorOfSectorActionDate { get; set; }
        [JsonProperty("viceDeputyGovernorOfSectorActionNote")]
        public string ViceDeputyGovernorOfSectorActionNote { get; set; }

        [JsonProperty("deputyGovernorOfHCActioAr")]
        public string DeputyGovernorOfHCActionAr { get; set; }
        [JsonProperty("deputyGovernorOfHCActioEn")]
        public string DeputyGovernorOfHCActionEn { get; set; }
        [JsonProperty("deputyGovernorOfHCActioDate")]
        public DateTime? DeputyGovernorOfHCActionDate { get; set; }
        [JsonProperty("deputyGovernorOfHCActioNote")]
        public string DeputyGovernorOfHCActionNote { get; set; }

        [JsonProperty("governorActionAr")]
        public string GovernorActionAr { get; set; }
        [JsonProperty("governorActionEn")]
        public string GovernorActionEn { get; set; }
        [JsonProperty("governorActionDate")]
        public DateTime? GovernorActionDate { get; set; }
        [JsonProperty("governorActionNote")]
        public string GovernorActionNote { get; set; }
    }
}
