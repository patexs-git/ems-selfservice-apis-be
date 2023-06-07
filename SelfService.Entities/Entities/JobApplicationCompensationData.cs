 using Newtonsoft.Json;
using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class JobApplicationCompensationData : Entity
    {
        public float OldBasicSalary { get; set; } 
        public float OldTransportationAllowance { get; set; } 
        public float OldHousingAllowance { get; set; } 
        public float OldK9 { get; set; } 
        public float OldFieldPortAllowance { get; set; } 
        public float OldDistantLocationAllowance { get; set; } 
        public float OldReaLocationAllowance { get; set; } 
        public float OldTotalSalary { get; set; } 
        public int OldGrade { get; set; }
        public float OldDomesticAllowance { get; set; } 
        public float FutureBasicSalary { get; set; } 
        public float FutureTransportationAllowance { get; set; } 
        public float FutureHousingAllowance { get; set; } 
        public float FutureK9 { get; set; } 
        public float FutureFieldPortAllowance { get; set; } 
        public float FutureDistantLocationAllowance { get; set; } 
        public float FutureTotalSalary { get; set; } 
        public int FutureGrade { get; set; }
        public float FutureDomesticAllowance { get; set; } 
        public float FutureReaLocationAllowance { get; set; }
        public float UpdatedFutureBasicSalary { get; set; }
        public float UpdatedFutureTransportationAllowance { get; set; }
        public float UpdatedFutureHousingAllowance { get; set; }
        public float UpdatedFutureK9 { get; set; }
        public float UpdatedFutureFieldPortAllowance { get; set; }
        public float UpdatedFutureDistantLocationAllowance { get; set; }
        public float UpdatedFutureTotalSalary { get; set; }
        public float UpdatedFutureDomesticAllowance { get; set; }
        public float UpdatedFutureReaLocationAllowance { get; set; }
        public string UpdatedFutureBasicSalaryResons { get; set; }
        public string UpdatedFutureTransportationAllowanceResons { get; set; }
        public string UpdatedFutureHousingAllowanceResons { get; set; }
        public string UpdatedFutureK9Resons { get; set; }
        public string UpdatedFutureFieldPortAllowanceResons { get; set; }
        public string UpdatedFutureDistantLocationAllowanceResons { get; set; }
        public string UpdatedFutureDomesticAllowanceResons { get; set; }
        public string UpdatedFutureReaLocationAllowanceResons { get; set; }
        public float KilosNumber { get; set; }
        public Guid JobApplicationId { get; set; }
        public virtual JobApplication JobApplication { get; set; }
    }
}
