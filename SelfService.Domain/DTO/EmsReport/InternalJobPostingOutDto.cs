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
        public string NameEn { get; set; }
        [JsonProperty("requestStatusAr")]
        public string NameAr { get; set; }
        [JsonProperty("pendingOnRole")]
        public Guid? RequestPendingOnId { get; set; }
        [JsonProperty("requesterEmail")]
        public string CreatedByEmail { get; set; }
        [JsonProperty("createdByNameEn")]
        public string CreatedByNameEn { get; set; }
        [JsonProperty("createdByName")]
        public string CreatedByNameAr { get; set; }
        [JsonProperty("requestDate")]
        public DateTime CreatedDate { get; set; }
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
        [JsonProperty("employeeNameEn")]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("employeeNameAr")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("jobCode")]
        public string Code { get; set; }
        [JsonProperty("jobTitle")]
        public string Title { get; set; }
        [JsonProperty("joTitAr")]
        public string TitleAr { get; set; }
        [JsonProperty("joTitEn")]
        public string TitleEn { get; set; }
        [JsonProperty("applicantJobCode")]
        public int? ApplicantJobCode { get; set; }
        [JsonProperty("applicantJobTitle")]
        public int? ApplicantJobTitle { get; set; }
        [JsonProperty("applicantLocation")]
        public int? ApplicantLocation { get; set; }
        [JsonProperty("sectorDeputyship")]
        public string SectorDeputyship { get; set; }
        [JsonProperty("generaldepartment")]
        public string GeneralDepartment { get; set; }
        [JsonProperty("location")]
        public string Location { get; set; }
        [JsonProperty("internalJobScore ")]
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
        public int YearsOfExperience { get; set; }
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
        [JsonProperty("gMOfHiringActionActionAr")]
        public string GMOfHiringActionActionAr { get; set; }
        [JsonProperty("gMOfHiringActionActionEn")]
        public string GMOfHiringActionActionEn { get; set; }
        [JsonProperty("gMOfHiringActionActionNote")]
        public string GMOfHiringActionActionNote { get; set; }
        [JsonProperty("gMOfHiringActionActionDate")]
        public DateTime? GMOfHiringActionActionDate { get; set; }
        [JsonProperty("securityTeamActionActionAr")]
        public string SecurityTeamActionActionAr { get; set; }
        [JsonProperty("securityTeamActionActionEn")]
        public string SecurityTeamActionActionEn { get; set; }
        [JsonProperty("securityTeamActionActionNote")]
        public string SecurityTeamActionActionNote { get; set; }
        [JsonProperty("securityTeamActionActionDate")]
        public DateTime? SecurityTeamActionActionDate { get; set; }
        [JsonProperty("compensationTeamActionActionAr")]
        public string CompensationTeamActionActionAr { get; set; }
        [JsonProperty("compensationTeamActionActionEn")]
        public string CompensationTeamActionActionEn { get; set; }
        [JsonProperty("compensationTeamActionActionNote")]
        public string CompensationTeamActionActionNote { get; set; }
        [JsonProperty("compensationTeamActionActionDate")]
        public DateTime? CompensationTeamActionActionDate { get; set; }
        [JsonProperty("compensationManagerActionActionAr")]
        public string CompensationManagerActionActionAr { get; set; }
        [JsonProperty("compensationManagerActionActionEn")]
        public string CompensationManagerActionActionEn { get; set; }
        [JsonProperty("compensationManagerActionActionNote")]
        public string CompensationManagerActionActionNote { get; set; }
        [JsonProperty("compensationManagerActionActionDate")]
        public DateTime? CompensationManagerActionActionDate { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionActionAr")]
        public string GMOfTalentPerformanceActionActionAr { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionActionEn")]
        public string GMOfTalentPerformanceActionActionEn { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionActionNote")]
        public string GMOfTalentPerformanceActionActionNote { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionActionDate")]
        public DateTime? GMOfTalentPerformanceActionActionDate { get; set; }
        [JsonProperty("deputyGovernorActionActionAr")]
        public string DeputyGovernorActionActionAr { get; set; }
        [JsonProperty("deputyGovernorActionActionEn")]
        public string DeputyGovernorActionActionEn { get; set; }
        [JsonProperty("deputyGovernorActionActionNote")]
        public string DeputyGovernorActionActionNote { get; set; }
        [JsonProperty("deputyGovernorActionActionDate")]
        public DateTime? DeputyGovernorActionActionDate { get; set; }
        [JsonProperty("governorActionActionAr")]
        public string GovernorActionActionAr { get; set; }
        [JsonProperty("governorActionActionEn")]
        public string GovernorActionActionEn { get; set; }
        [JsonProperty("governorActionActionNote")]
        public string GovernorActionActionNote { get; set; }
        [JsonProperty("governorActionActionDate")]
        public DateTime? GovernorActionActionDate { get; set; }
    }
}
