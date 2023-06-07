using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.CompensationJobVacancyApplications
{
    public class JobVacancyApplicationsCompansationForManagerOrAfterManagerSendBack
    {
        [JsonProperty("compasJobAppId")]
        public Guid Id { get; set; }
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
        [JsonProperty("oldReaLocationAllowance ")]
        public float OldReaLocationAllowance { get; set; }
        [JsonProperty("oldTotalSalary")]
        public float OldTotalSalary { get; set; }
        [JsonProperty("oldGrade")]
        public int OldGrade { get; set; }
        [JsonProperty("oldDomesticAllowance")]
        public float OldDomesticAllowance { get; set; }
        [JsonProperty("futurebasicSalary")]
        public float FutureBasicSalary { get; set; }
        [JsonProperty("futuretransportationAllowance")]
        public float FutureTransportationAllowance { get; set; }
        [JsonProperty("housingAllowance")]
        public float FutureHousingAllowance { get; set; }
        [JsonProperty("futurek9")]
        public float FutureK9 { get; set; }
        [JsonProperty("futureFieldPortAllowance")]
        public float FutureFieldPortAllowance { get; set; }
        [JsonProperty("futuredistantLocationAllowance")]
        public float FutureDistantLocationAllowance { get; set; }
        [JsonProperty("futureTotalSalary")]
        public float FutureTotalSalary { get; set; }
        [JsonProperty("futureGrade")]
        public int FutureGrade { get; set; }
        [JsonProperty("futureDomesticAllowance")]
        public float FutureDomesticAllowance { get; set; }
        [JsonProperty("futureReaLocationAllowance ")]
        public float FutureReaLocationAllowance { get; set; }
        [JsonProperty("kilosNumbers")]
        public float KilosNumber { get; set; }
        [JsonProperty("updatedFutureBasicSalary")]
        public float UpdatedFutureBasicSalary { get; set; }
        [JsonProperty("updatedFutureTransportationAllowance")]
        public float UpdatedFutureTransportationAllowance { get; set; }
        [JsonProperty("updatedFutureHousingAllowance")]
        public float UpdatedFutureHousingAllowance { get; set; }
        [JsonProperty("updatedFutureK9")]
        public float UpdatedFutureK9 { get; set; }
        [JsonProperty("updatedFutureFieldPortAllowance")]
        public float UpdatedFutureFieldPortAllowance { get; set; }
        [JsonProperty("updatedFutureDistantLocationAllowance")]
        public float UpdatedFutureDistantLocationAllowance { get; set; }
        [JsonProperty("updatedFutureTotalSalary")]
        public float UpdatedFutureTotalSalary { get; set; }
        [JsonProperty("updatedFutureDomesticAllowance")]
        public float UpdatedFutureDomesticAllowance { get; set; }
        [JsonProperty("updatedFutureReaLocationAllowance")]
        public float UpdatedFutureReaLocationAllowance { get; set; }
        [JsonProperty("updatedFutureBasicSalaryResons")]
        public float UpdatedFutureBasicSalaryResons { get; set; }
        [JsonProperty("updatedFutureTransportationAllowanceResons")]
        public float UpdatedFutureTransportationAllowanceResons { get; set; }
        [JsonProperty("updatedFutureHousingAllowanceResons")]
        public float UpdatedFutureHousingAllowanceResons { get; set; }
        [JsonProperty("updatedFutureK9Resons")]
        public float UpdatedFutureK9Resons { get; set; }
        [JsonProperty("updatedFutureFieldPortAllowanceResons")]
        public float UpdatedFutureFieldPortAllowanceResons { get; set; }
        [JsonProperty("updatedFutureDistantLocationAllowanceResons")]
        public float UpdatedFutureDistantLocationAllowanceResons { get; set; }
        [JsonProperty("updatedFutureDomesticAllowanceResons")]
        public float UpdatedFutureDomesticAllowanceResons { get; set; }
        [JsonProperty("updatedFutureReaLocationAllowanceResons")]
        public float UpdatedFutureReaLocationAllowanceResons { get; set; }
        [JsonProperty("jobAppId")]
        public Guid JobApplicationId { get; set; }

    }
}
