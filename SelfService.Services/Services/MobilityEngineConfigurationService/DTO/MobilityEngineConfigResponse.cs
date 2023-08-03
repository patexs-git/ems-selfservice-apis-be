using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.MobilityEngineConfigurationService.DTO
{
    public class MobilityEngineConfigResponse : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        [JsonProperty("posiTitle")]
        public bool PositionTitle { get; set; }
        [JsonProperty("mobiIndex")]
        public bool MobilityIndex { get; set; }
        [JsonProperty("grade")]
        public bool Grade { get; set; }
        [JsonProperty("limitEmpPerDep")]
        public bool LimitNoOfEmployeesPerDepartment { get; set; }
        [JsonProperty("Dept")]
        public bool Department { get; set; }
        [JsonProperty("dummyDemographics")]
        public bool DummyDemographics { get; set; }
        [JsonProperty("empCurrentPort")]
        public bool EmployeeCurrentPort { get; set; }
        [JsonProperty("PrevEmpViolationDestinationPort")]
        public bool PreviousEmpViolationAtDestinationPort { get; set; }
        [JsonProperty("empPreferredPort")]
        public bool EmpPreferredPort { get; set; }
        [JsonProperty("portCPriority")]
        public bool PortCPriority { get; set; }
        [JsonProperty("empExemptedRotation")]
        public bool EmpExemptedFromRotation { get; set; }
        [JsonProperty("limitSwapsPerEmp")]
        public bool LimitOnNoOfSwapsPerEmp { get; set; }
        [JsonProperty("maxSwapsPerEmp")]
        public int MaxNoOfSwapsPerEmp { get; set; }
        [JsonProperty("mobEngineDetails")]
        public string EMSMobEngineConfigDetail { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; } = false;
        [JsonIgnore]
        public string ModifiedByName { get; set; }
        [JsonIgnore]
        public string CreatedByName { get; set; }
        [JsonIgnore]
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        [JsonIgnore]
        public string CreatedById { get; set; }
        [JsonIgnore]
        public DateTime? ModifiedDate { get; set; }
        [JsonIgnore]
        public string ModifiedById { get; set; }
    }
}
