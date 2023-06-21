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

        // --------------------------------------------------
       
       

        [JsonProperty("sectorCode")]
        public int? SectorId { get; set; }
        
        [JsonProperty("sectorNameEn")]
        public string SectorEN { get; set; }
        
        [JsonProperty("sectorNameAr")]
        public string SectorAR { get; set; }
        
        [JsonProperty("generalDepartmentCode")]
        public int? GeneralDepartmentId { get; set; }
        
        [JsonProperty("generalDepartmentEn")]
        public string GeneralDepartmentEN { get; set; }
        
        [JsonProperty("generalDepartmentAr")]
        public string GeneralDepartmentAR { get; set; }
        
        [JsonProperty("locationCode")]
        public int? LocationId { get; set; }
        
        [JsonProperty("locationAr")]
        public string LocationAR { get; set; }
        
        [JsonProperty("locationEn")]
        public string LocationEN { get; set; }
        
        [JsonProperty("payGrade")]
        public int Grade { get; set; }

        // --------------------------------------
        [JsonProperty("applicantRequestId")]
        public string applicantRequestId { get; set; }

        [JsonProperty("employeeId")]
        public string EmployeeCode { get; set; }
        [JsonProperty("employeeNameEn")]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("employeeNameAr")]
        public string EmployeeNameAr { get; set; }

        // the  job of Requester
        [JsonProperty("jobCode")]
        public string Code { get; set; }
        [JsonProperty("jobTitle")]
        public string Title { get; set; }
        [JsonProperty("applicantJobCode")]
        public int? applicantJobCode { get; set; }
        [JsonProperty("applicantJobTitle")]
        public int? applicantJobTitle { get; set; }
        [JsonProperty("applicantLocation")]
        public int? applicantLocation { get; set; }

        // -----------Missing-----------
        [JsonProperty("sectorDeputyship")]
        public string sectorDeputyship { get; set; }
         [JsonProperty("generaldepartment")]
        public string generaldepartment { get; set; }
         [JsonProperty("location")]
        public string location { get; set; }
         [JsonProperty("internalJobScore ")]
        public string internalJobScore { get; set; }
         [JsonProperty("specialCaseScore")]
        public string specialCaseScore { get; set; }
         [JsonProperty("assessment")]
        public string assessment { get; set; }
         [JsonProperty("interview")]
        public string interview { get; set; }
         [JsonProperty("totalScore")]
        public string totalScore { get; set; }
         [JsonProperty("match")]
        public string match { get; set; }
         [JsonProperty("reasonForNotSelecting")]
        public string reasonForNotSelecting { get; set; }
         [JsonProperty("rank")]
        public string rank { get; set; }
         [JsonProperty("rankReason")]
        public string rankReason { get; set; }
         [JsonProperty("yearsOfExperience")]
        public string yearsOfExperience { get; set; }
         [JsonProperty("jobGrade")]
        public string jobGrade { get; set; }
         [JsonProperty("specialization")]
        public string specialization { get; set; }
         [JsonProperty("competencies")]
        public string competencies { get; set; }
         [JsonProperty("qualification")]
        public string qualification { get; set; }
         [JsonProperty("linkedInProfile")]
        public string linkedInProfile { get; set; } 
        [JsonProperty("hasRelatives")]
        public string hasRelatives { get; set; }
        // --------------------------



        [JsonProperty("hiringManagerActionAr")] 
        public string hiringManagerActionAr { get; set; }
        [JsonProperty("hiringManagerActionEn")]
        public string hiringManagerActionEn { get; set; }

        [JsonProperty("hiringManagerActionNote")]
        public string hiringManagerActionNote { get; set; }

        [JsonProperty("hiringManagerActionDate")]
        public DateTime? hiringManagerActionDate { get; set; }


        //// ----------------------------------------

        [JsonProperty("hrbpActionAr")]
        public string hrbpActionAr { get; set; }

        [JsonProperty("hrbpActionEn")]
        public string hrbpActionEn { get; set; }

        [JsonProperty("hrbpActionNote")]
        public string hrbpActionNote { get; set; }

        [JsonProperty("hrbpActionDate")]
        public DateTime? hrbpActionDate { get; set; }


        //// ----------------------------------------

        [JsonProperty("recruiterActionAr")]
        public string recruiterActionAr { get; set; }

        [JsonProperty("recruiterActionEn")]
        public string recruiterActionEn { get; set; }

        [JsonProperty("recruiterActionNote")]
        public string recruiterActionNote { get; set; }

        [JsonProperty("recruiterActionDate")]
        public DateTime? recruiterActionDate { get; set; }


        //// ----------------------------------------

        [JsonProperty("gMOfHiringActionActionAr")]
        public string gMOfHiringActionActionAr { get; set; }

        [JsonProperty("gMOfHiringActionActionEn")]
        public string gMOfHiringActionActionEn { get; set; }

        [JsonProperty("gMOfHiringActionActionNote")]
        public string gMOfHiringActionActionNote { get; set; }

        [JsonProperty("gMOfHiringActionActionDate")]
        public DateTime? gMOfHiringActionActionDate { get; set; }


        //// ----------------------------------------

        
        [JsonProperty("securityTeamActionActionAr")]
        public string securityTeamActionActionAr { get; set; }

        [JsonProperty("securityTeamActionActionEn")]
        public string securityTeamActionActionEn { get; set; }

        [JsonProperty("securityTeamActionActionNote")]
        public string securityTeamActionActionNote { get; set; }

        [JsonProperty("securityTeamActionActionDate")]
        public DateTime? securityTeamActionActionDate { get; set; }


        //// ----------------------------------------

        [JsonProperty("compensationTeamActionActionAr")]
        public string compensationTeamActionActionAr { get; set; }

        [JsonProperty("compensationTeamActionActionEn")]
        public string compensationTeamActionActionEn { get; set; }

        [JsonProperty("compensationTeamActionActionNote")]
        public string compensationTeamActionActionNote { get; set; }

        [JsonProperty("compensationTeamActionActionDate")]
        public DateTime? compensationTeamActionActionDate { get; set; }


        //// ----------------------------------------

        [JsonProperty("compensationManagerActionActionAr")]
        public string compensationManagerActionActionAr { get; set; }

        [JsonProperty("compensationManagerActionActionEn")]
        public string compensationManagerActionActionEn { get; set; }

        [JsonProperty("compensationManagerActionActionNote")]
        public string compensationManagerActionActionNote { get; set; }

        [JsonProperty("compensationManagerActionActionDate")]
        public DateTime? compensationManagerActionActionDate { get; set; }


        //// ----------------------------------------

        [JsonProperty("gMOfTalentPerformanceActionActionAr")]
        public string gMOfTalentPerformanceActionActionAr { get; set; }

        [JsonProperty("gMOfTalentPerformanceActionActionEn")]
        public string gMOfTalentPerformanceActionActionEn { get; set; }

        [JsonProperty("gMOfTalentPerformanceActionActionNote")]
        public string gMOfTalentPerformanceActionActionNote { get; set; }

        [JsonProperty("gMOfTalentPerformanceActionActionDate")]
        public DateTime? gMOfTalentPerformanceActionActionDate { get; set; }


        //// ----------------------------------------

        [JsonProperty("deputyGovernorActionActionAr")]
        public string deputyGovernorActionActionAr { get; set; }

        [JsonProperty("deputyGovernorActionActionEn")]
        public string deputyGovernorActionActionEn { get; set; }

        [JsonProperty("deputyGovernorActionActionNote")]
        public string deputyGovernorActionActionNote { get; set; }

        [JsonProperty("deputyGovernorActionActionDate")]
        public DateTime? deputyGovernorActionActionDate { get; set; }


        //// ----------------------------------------

        [JsonProperty("governorActionActionAr")]
        public string governorActionActionAr { get; set; }

        [JsonProperty("governorActionActionEn")]
        public string governorActionActionEn { get; set; }

        [JsonProperty("governorActionActionNote")]
        public string governorActionActionNote { get; set; }

        [JsonProperty("governorActionActionDate")]
        public DateTime? governorActionActionDate { get; set; }
    }
}
