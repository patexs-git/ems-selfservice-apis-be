using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EmployeeCareerPathMovmentBPMRespone
    {
        [JsonProperty("getEmpCareerPathRs")]
        public EmployeeCareerPathMovmentResponse BPMResponse { get; set; }
        [JsonProperty("verticalMovementsCount")]
        public int VerticalMovementsCount 
        { 
            get 
            {
                if (BPMResponse != null)
                {
                    return BPMResponse.CareerPathVerticalMovment.Count();
                }
                return 0;
            } 
        }
        [JsonProperty("horizontaMovementsCount")]
        public int HorizontaMovementsCount 
        {
            get
            {
                if (BPMResponse != null)
                {
                    return BPMResponse.CareerPathHorizontalMovment.Count();
                }
                return 0;
            }
        }
        [JsonProperty("wideRangMovementsCount")]
        public int WideRangMovementsCount 
        {
            get
            {
                if (BPMResponse != null)
                {
                    return BPMResponse.CareerPathWideRangeMovment.Count();
                }
                return 0;
            }
        }
        [JsonProperty("totalCount")]
        public int TotalCount 
        {
            get
            {
                if (BPMResponse != null)
                {
                    return VerticalMovementsCount + HorizontaMovementsCount + WideRangMovementsCount;
                }
                return 0;
            }
        }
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
        [JsonProperty("jobFamilyNameAR")]
        public string JobFamilyNameAr { get; set; }
        [JsonProperty("jobFamilyNameEN")]
        public string JobFamilyNameEn { get; set; }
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
