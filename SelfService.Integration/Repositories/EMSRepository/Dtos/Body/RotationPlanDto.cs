using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Body
{
    public class RotationPlanDto
    {
        public string Id { get; set; }
        public RotationPlanConfig Config { get; set; }
    }

    public class RotationPlanConfig
    {
        [JsonProperty("BR_position_title")]
        public bool? PositionTitle { get; set; }
        [JsonProperty("BR_exemptions")]
        public bool? EmpExemptedFromRotation { get; set; }
        [JsonProperty("BR_swap")]
        public bool? BR_swap { get; set; }
        [JsonProperty("swap_id")]
        public string EmployeeCode { get; set; } // //in case request is swapping, share swapped emp id
        [JsonProperty("BR_selected_candidtes")]
        public bool? BR_selected_candidtes { get; set; }
        [JsonProperty("candidtes")]
        public List<string> Candidates { get; set; }
        [JsonProperty("BR_location")]
        public bool? BR_location { get; set; }
        [JsonProperty("BR_garde")]
        public bool? BR_garde { get; set; }
        [JsonProperty("BR_sector")]
        public bool? BR_sector { get; set; }
        [JsonProperty("BR_home_port")]
        public bool? EmployeeCurrentPort { get; set; }
        [JsonProperty("BR_organization_percentage_limit")]
        public bool? Department { get; set; }
        //[JsonProperty("BR_exemption")]
        //public bool EmpExemptedFromRotation { get; set; }
        [JsonProperty("BR_violation")]
        public bool? PreviousEmpViolationAtDestinationPort { get; set; }
        [JsonProperty("BR_limit_number_of_swaps")]
        public bool? LimitOnNoOfSwapsPerEmp { get; set; }
        [JsonProperty("max_number_of_swamps")]
        public int? MaxNoOfSwapperEmp { get; set; }
        [JsonProperty("organization_percentage_limit")]
        public int? MaxPerDept { get; set; }
        [JsonProperty("sectors")]
        public List<string> Sectors { get; set; }
        [JsonProperty("position_titles")]
        public List<string> positionTitles { get; set; }
        [JsonProperty("IC_payGrades_lookup")]
        public List<string> IcPayGradesLookup { get; set; }
        [JsonProperty("supervisor_payGrades_lookups")]
        public List<string> supervisorPayGradesLookups { get; set; }
        [JsonProperty("locations")]
        public List<string> Locations { get; set; }
        [JsonProperty("exemptions")]
        public List<string> Exemptions { get; set; }
        [JsonProperty("BR_allow_IC_grade_variation")]
        public bool? Grade { get; set; }
        [JsonProperty("IC_grade_variation")]
        public int? IcGradeVariation { get; set; }

        [JsonProperty("Min_grade")]
        public string MinGrade { get; set; }

        [JsonProperty("Max_grade")]
        public string MaxGrade { get; set; }
        [JsonProperty("Rotation_Period")]
        public string RotationPeriod { get; set; }
        [JsonProperty("Seizure_scores")]
        public List<SeizureEmployeeScore> SeizureEmployeeScores { get; set; }
        
        [JsonProperty("empPreferredPort")]
        public bool? EmpPreferredPort { get; set; }
        [JsonProperty("empExemptedFromRotation")]
        public bool? EmpexemptedFromRotation { get; set; }
        [JsonProperty("exemptionPeriod")]
        public int? ExemptionPeriod { get; set; }
        [JsonProperty("MaxNoAssignmentsPerYear")]
        public string MaxNoAssignmentsPerYear { get; set; }
        //[JsonProperty("maxPercentagePerDept")]
        //public int? MaxPercentagePerDept { get; set; } 
        [JsonProperty("allowRotationForSameJobFamily")]
        public bool? AllowRotationForSameJobFamily { get; set; }
        [JsonProperty("noOfEmployees")]
        public int? NoOfEmployees { get; set; }
        [JsonProperty("demographic_sheet")]
        public List<MobilityEngineViolationDto> DemographicSheet { get; set; }
    }

    public class SeizureEmployeeScore
    {
        [JsonProperty("empID")]
        public string EmployeeId { get; set; }
        [JsonProperty("score")]
        public decimal Score { get; set; }
    }

    public class MobilityEngineViolationDto
    {
        [JsonProperty("EmployeeID")]
        public string EmployeeId { get; set; }
        [JsonProperty("LocationID")]
        public string LocationId { get; set; }
    }
}
