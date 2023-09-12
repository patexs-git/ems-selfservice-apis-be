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


        [JsonProperty("allowRotatSamJobFamily")]
        public bool MobilityIndex { get; set; }


        [JsonProperty("allowRotatDiffGrades")]
        public bool Grade { get; set; }


        //[JsonProperty("limitNoEmpPerDept")]
        //public bool LimitNoOfEmployeesPerDepartment { get; set; }


        [JsonProperty("limitNoEmpPerDept")]
        public bool Department { get; set; }


        //[JsonProperty("dummyDemographics")]
        //public bool DummyDemographics { get; set; }


        [JsonProperty("rotatEmpHomePort")]
        public bool EmployeeCurrentPort { get; set; }


        [JsonProperty("PrevEmpViolationDestinationPort")]
        public bool PreviousEmpViolationAtDestinationPort { get; set; }


        [JsonProperty("rotatEmpPrefPortOnly")]
        public bool EmpPreferredPort { get; set; }


        //[JsonProperty("portCPriority")]
        //public bool PortCPriority { get; set; }


        [JsonProperty("rotatEmpExemptedRotat")]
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

        [JsonProperty("minGrade")]
        public string MinGrade { get; set; }
        [JsonProperty("allowDiffGradesWhileRotat")]
        public int? AllowedDiffInGrade { get; set; }


        [JsonProperty("maxPerForRotatPerDept")]
        public int? MaxPerDept { get; set; }
        [JsonProperty("exemptionPeriod")]
        public int? ExemptionPeriod { get; set; }
        [JsonProperty("noDaysBeforeRotatEnd")]
        public int? DaysBeforeRotationEnd { get; set; }
        [JsonProperty("demographicSheetId")]
        public Guid? SheetId { get; set; }
        [JsonProperty("demographicSheetURL")]
        public string SheetUrl { get; set; }
        [JsonProperty("demographicSheetName")]
        public string SheetName { get; set; }
    }
}
