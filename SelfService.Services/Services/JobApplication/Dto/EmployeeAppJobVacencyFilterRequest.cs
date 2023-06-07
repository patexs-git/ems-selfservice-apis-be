using Newtonsoft.Json;
using SelfService.Domain.DTO.JobInternal;
using SelfService.Services.Services.EMS.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class EmployeeAppJobVacencyFilterRequest
    {
        [JsonProperty("jobTitlLst")]
        public List<JobTitleDto> JobTitleList { get; set; }
        [JsonProperty("deptList")]
        public List<DepartmentDto> Department { get; set; }
        [JsonProperty("appDateTo")]
        public DateTime? ApplicationDateTo { get; set; }
        [JsonProperty("appDateFrom")]
        public DateTime? ApplicationDateFrom { get; set; }
        [JsonProperty("appStusId")]
        public int? RequestStatusId { get; set; }
        public int? Skip { get; set; }
        public int? Take { get; set; }
    }

}
