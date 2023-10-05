using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmsReport
{
    public class InternalJobPostingOutDto
    {
        [JsonProperty("requestNo")]
        public string RequestOrder { get; set; }
        [JsonProperty("requestStatusEn")]
        public string ReqStatusNameEn { get; set; }
        [JsonProperty("requestStatusAr")]
        public string ReqStatusNameAr { get; set; }
        [JsonProperty("pendingOnRoleEn")]
        public string RequestPendingOnEn { get; set; }
        [JsonProperty("pendingOnRoleAr")]
        public string RequestPendingOnAr { get; set; }
        [JsonProperty("requesterEmail")]
        public string CreatedByEmail { get; set; }
        [JsonProperty("requesterName")]
        public string CreatedByNameAr { get; set; }
        [JsonProperty("requestDate")]
        public DateTime CreatedDate { get; set; }
        [JsonProperty("jobCode")]
        public string JobVacancyJobCode { get; set; }
        [JsonProperty("jobTitle")]
        public string JobVacancyJobTitle { get; set; }
        [JsonProperty("sectorCode")]
        public string SectorId { get; set; }
        [JsonProperty("sectorNameEn")]
        public string SectorEN { get; set; }
        [JsonProperty("sectorNameAr")]
        public string SectorAR { get; set; }
        [JsonProperty("generalDepartmentCode")]
        public string GeneralDepartmentId { get; set; }
        [JsonProperty("generalDepartmentEn")]
        public string GeneralDepartmentEN { get; set; }
        [JsonProperty("generalDepartmentAr")]
        public string GeneralDepartmentAR { get; set; }
        [JsonProperty("locationCode")]
        public string LocationId { get; set; }
        [JsonProperty("locationAr")]
        public string LocationAR { get; set; }
        [JsonProperty("locationEn")]
        public string LocationEN { get; set; }
        [JsonProperty("payGrade")]
        public string Grade { get; set; }
        [JsonProperty("applicantRequestId")]
        public string ApplicantRequestId { get; set; }
        [JsonProperty("employeeId")]
        public string EmployeeCode { get; set; }
        [JsonProperty("employeeName")]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("employeeEmail")]
        public string EmployeeEmail { get; set; }
        [JsonProperty("applicantJobCode")]
        public string ApplicantJobCode { get; set; }
        [JsonProperty("applicantJobTitle")]
        public string ApplicantJobTitle { get; set; }
        [JsonProperty("applicantGeneralDepartmentId")]
        public string ApplicantGeneralDepartmentId { get; set; }
        [JsonProperty("applicantGeneralDepartmentEn")]
        public string ApplicantGeneralDepartmentEn { get; set; }
        [JsonProperty("applicantGeneralDepartmentAr")]
        public string ApplicantGeneralDepartmentAr { get; set; }
        [JsonProperty("applicantLocationAr")]
        public string ApplicantLocationAr { get; set; }
        [JsonProperty("applicantLocationEn")]
        public string ApplicantLocationEn { get; set; }
        [JsonProperty("sectorDeputyship")]
        public string SectorDeputyship { get; set; }
        [JsonProperty("internalJobScore")]
        public double? InternalJobScore { get; set; }
        [JsonProperty("specialCaseScore")]
        public double? SpecialCaseScore { get; set; }
        [JsonProperty("assessment")]
        public double? Assessment { get; set; }
        [JsonProperty("interview")]
        public double? Interview { get; set; }
        [JsonProperty("totalScore")]
        public double? TotalScore { get; set; }
        [JsonProperty("match")]
        public double? Match { get; set; }
        [JsonProperty("reasonForNotSelecting")]
        public string ReasonForNotSelecting { get; set; }
        [JsonProperty("rank")]
        public int? Rank { get; set; }
        [JsonProperty("rankReason")]
        public string RankReason { get; set; }
        [JsonProperty("yearsOfExperience")]
        public decimal YearsOfExperience { get; set; }
        [JsonProperty("jobGrade")]
        public string JobGrade { get; set; }
        [JsonProperty("specialization")]
        public string Specialization { get; set; }
        [JsonProperty("competencies")]
        public string Competencies { get; set; }
        [JsonProperty("qualification")]
        public string Qualification { get; set; }
        [JsonProperty("linkedInProfile")]
        public string LinkedInProfile { get; set; }
        [JsonProperty("hasRelatives")]
        public bool HasRelatives { get; set; }
        [JsonProperty("hiringManagerActionAr")]
        public string HiringManagerActionAr { get; set; }
        [JsonProperty("hiringManagerActionEn")]
        public string HiringManagerActionEn { get; set; }
        [JsonProperty("hiringManagerActionNote")]
        public string HiringManagerActionNote { get; set; }
        [JsonProperty("hiringManagerActionDate")]
        public DateTime? HiringManagerActionDate { get; set; }
        [JsonProperty("deputyGovOfHiringManagerActionAr")]
        public string depGovHiringManagerActionAr { get; set; }
        [JsonProperty("deputyGovOfHiringManagerActionEn")]
        public string depGovHiringManagerActionEn { get; set; }
        [JsonProperty("deputyGovOfHiringManagerActionNote")]
        public string depGovHiringManagerActionNote { get; set; }
        [JsonProperty("deputyGovOfHiringManagerActionDate")]
        public DateTime? depGovHiringManagerActionDate { get; set; }
        [JsonProperty("hrbpActionAr")]
        public string HrbpActionAr { get; set; }
        [JsonProperty("hrbpActionEn")]
        public string HrbpActionEn { get; set; }
        [JsonProperty("hrbpActionNote")]
        public string HrbpActionNote { get; set; }
        [JsonProperty("hrbpActionDate")]
        public DateTime? HrbpActionDate { get; set; }
        [JsonProperty("recruiterActionAr")]
        public string RecruiterActionAr { get; set; }
        [JsonProperty("recruiterActionEn")]
        public string RecruiterActionEn { get; set; }
        [JsonProperty("recruiterActionNote")]
        public string RecruiterActionNote { get; set; }
        [JsonProperty("recruiterActionDate")]
        public DateTime? RecruiterActionDate { get; set; }
        [JsonProperty("gMOfHiringActionAr")]
        public string GMOfHiringActionActionAr { get; set; }
        [JsonProperty("gMOfHiringActionEn")]
        public string GMOfHiringActionActionEn { get; set; }
        [JsonProperty("gMOfHiringActionNote")]
        public string GMOfHiringActionActionNote { get; set; }
        [JsonProperty("gMOfHiringActionDate")]
        public DateTime? GMOfHiringActionActionDate { get; set; }
        [JsonProperty("securityTeamActionAr")]
        public string SecurityTeamActionActionAr { get; set; }
        [JsonProperty("securityTeamActionEn")]
        public string SecurityTeamActionActionEn { get; set; }
        [JsonProperty("securityTeamActionNote")]
        public string SecurityTeamActionActionNote { get; set; }
        [JsonProperty("securityTeamActionDate")]
        public DateTime? SecurityTeamActionActionDate { get; set; }
        [JsonProperty("compensationTeamActionAr")]
        public string CompensationTeamActionActionAr { get; set; }
        [JsonProperty("compensationTeamActionEn")]
        public string CompensationTeamActionActionEn { get; set; }
        [JsonProperty("compensationTeamActionNote")]
        public string CompensationTeamActionActionNote { get; set; }
        [JsonProperty("compensationTeamActionDate")]
        public DateTime? CompensationTeamActionActionDate { get; set; }
        [JsonProperty("compensationManagerActionAr")]
        public string CompensationManagerActionActionAr { get; set; }
        [JsonProperty("compensationManagerActionEn")]
        public string CompensationManagerActionActionEn { get; set; }
        [JsonProperty("compensationManagerActionNote")]
        public string CompensationManagerActionActionNote { get; set; }
        [JsonProperty("compensationManagerActionDate")]
        public DateTime? CompensationManagerActionActionDate { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionAr")]
        public string GMOfTalentPerformanceActionActionAr { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionEn")]
        public string GMOfTalentPerformanceActionActionEn { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionNote")]
        public string GMOfTalentPerformanceActionActionNote { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionDate")]
        public DateTime? GMOfTalentPerformanceActionActionDate { get; set; }
        [JsonProperty("deputyGovernorActionAr")]
        public string DeputyGovernorActionActionAr { get; set; }
        [JsonProperty("deputyGovernorActionEn")]
        public string DeputyGovernorActionActionEn { get; set; }
        [JsonProperty("deputyGovernorActionNote")]
        public string DeputyGovernorActionActionNote { get; set; }
        [JsonProperty("deputyGovernorActionDate")]
        public DateTime? DeputyGovernorActionActionDate { get; set; }
        [JsonProperty("governorActionAr")]
        public string GovernorActionActionAr { get; set; }
        [JsonProperty("governorActionEn")]
        public string GovernorActionActionEn { get; set; }
        [JsonProperty("governorActionNote")]
        public string GovernorActionActionNote { get; set; }
        [JsonProperty("governorActionDate")]
        public DateTime? GovernorActionActionDate { get; set; }
    }
}
