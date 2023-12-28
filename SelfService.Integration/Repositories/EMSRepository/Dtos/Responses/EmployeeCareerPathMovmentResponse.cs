using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EmployeeCareerPathMovmentBPMRespone
    {
        [JsonProperty("getEmpCareerPathRs")]
        public EmployeeCareerPathMovmentResponse BPMResponse { get; set; }
    }
    public class EmployeeCareerPathMovmentResponse
    {
        [JsonProperty("EmpjobInfo")]
        public EmployeeCareerPathEmpJobInfo EmployeeJobInfo { get; set; }

        [JsonProperty("verticalMovements")]
        public List<EmployeeCareerPathVerticalMovement> CareerPathVerticalMovment { get; set; }

        [JsonProperty("horizontalMovements")]
        public List<EmployeeCareerPathHorizontalMovement> CareerPathHorizontalMovment { get; set; }

        [JsonProperty("wideRangeMovements")]
        public List<EmployeeCareerPathWideRangeMovement> CareerPathWideRangeMovment { get; set; }
    }

    public class EmployeeCareerPathEmpJobInfo : BaseCareerPathMovementJobInfo { }

    public class EmployeeCareerPathVerticalMovement : EmployeeCareerPathMovementJobInfo { }
    public class EmployeeCareerPathHorizontalMovement : EmployeeCareerPathMovementJobInfo { }
    public class EmployeeCareerPathWideRangeMovement : EmployeeCareerPathMovementJobInfo { }

    public class EmployeeCareerPathMovementJobInfo : BaseCareerPathMovementJobInfo
    {

        [JsonProperty("techCompetencies")]
        public List<BaseCareerPathMovementJobCompetency> Competencies { get; set; }
    }


    public class BaseCareerPathMovementJobInfo
    {
        [JsonProperty("jobId")]
        public string JobId { get; set; }
        [JsonProperty("jobNameAR")]
        public string JobNameAr { get; set; }
        [JsonProperty("jobNameEN")]
        public string JobNameEn { get; set; }
        [JsonProperty("jobGrade")]
        public string JobGrade { get; set; }
        [JsonProperty("jobFamiy")]
        public string JobFamily { get; set; }
    }

    public class BaseCareerPathMovementJobCompetency
    {
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("nameAr")]
        public string CompNameAr { get; set; }
        [JsonProperty("nameEn")]
        public string CompNameEn { get; set; }
    }
}
