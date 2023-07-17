using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.CompensationJobVacancyApplications
{
    public class CompensationJobVacancyApplicationsDto
    {
        [JsonProperty("oldBasicSalary")]
        public float OldBasicSalary { get; set; }
        [JsonProperty("oldTransportationAllowance")]
        public float OldTransportationAllowance { get; set; }
        [JsonProperty("oldHousingAllowance")]
        public float OldHousingAllowance { get; set; }
        [JsonProperty("oldK9")]
        public float OldK9 { get; set; }
        [JsonProperty("oldFieldPortAllowance")]
        public float OldFieldPortAllowance { get; set; }
        [JsonProperty("oldDistantLocationAllowance")]
        public float OldDistantLocationAllowance { get; set; }
        [JsonProperty("oldReaLocationAllowance")]
        public float OldReaLocationAllowance { get; set; }
        [JsonProperty("oldTotalSalary")]
        public float OldTotalSalary { get; set; }
        [JsonProperty("oldGrade")]
        public string OldGrade { get; set; }
        [JsonProperty("oldDomesticAllowance")]
        public float OldDomesticAllowance { get; set; }
        [JsonProperty("futureBasicSalary")]
        public float FutureBasicSalary { get; set; }
        [JsonProperty("futureTransportationAllowance")]
        public float FutureTransportationAllowance { get; set; }
        [JsonProperty("futureHousingAllowance")]
        public float FutureHousingAllowance { get; set; }
        [JsonProperty("futureK9")]
        public float FutureK9 { get; set; }
        [JsonProperty("futureFieldPortAllowance")]
        public float FutureFieldPortAllowance { get; set; }
        [JsonProperty("futureDistantLocationAllowance")]
        public float FutureDistantLocationAllowance { get; set; }
        [JsonProperty("futureTotalSalary")]
        public float FutureTotalSalary { get; set; }
        [JsonProperty("futureGrade")]
        public string FutureGrade { get; set; } 
        [JsonProperty("futureDomesticAllowance")]
        public float FutureDomesticAllowance { get; set; }
        [JsonProperty("futureReaLocationAllowance")]
        public float FutureReaLocationAllowance { get; set; }
        [JsonProperty("kilosNumbers")]
        public float KilosNumber { get; set; }

        [JsonProperty("autoBasicSalary")]
        public float AutoBasicSalary { get; set; }
        [JsonProperty("autoTransportationAllowance")]
        public float AutoTransportationAllowance { get; set; }
        [JsonProperty("autoHousingAllowance")]
        public float AutoHousingAllowance { get; set; }
        [JsonProperty("autoK9")]
        public float AutoK9 { get; set; }
        [JsonProperty("autoFieldPortAllowance")]
        public float AutoFieldPortAllowance { get; set; }
        [JsonProperty("autoDistantLocationAllowance")]
        public float AutoDistantLocationAllowance { get; set; }
     
        [JsonProperty("autoDomesticAllowance")]
        public float AutoDomesticAllowance { get; set; }
        [JsonProperty("autoReaLocationAllowance")]
        public float AutoReaLocationAllowance { get; set; }
        [JsonProperty("autoTotalSalary")]
        public float AutoTotalSalary { get; set; }
        [JsonProperty("jobAppId")]
        public Guid JobAppId { get; set; }
        [JsonProperty("isTotalSaleryChange")]
        public bool IsTotalSaleryChange { get; set; }

    }
}
