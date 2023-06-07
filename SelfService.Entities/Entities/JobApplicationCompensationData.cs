using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class JobApplicationCompensationData : Entity
    {
        public double BasicSalary { get; set; }
        public double TransportationAllowance { get; set; }
        public double HousingAllowance { get; set; }
        public double K9 { get; set; }
        public double FieldPortAllowance { get; set; }
        public double DistantLocationAllowance { get; set; }
        public double TotalSalary { get; set; }
        public int Grade { get; set; }
        public string ReasonForChange { get; set; }
        public double Numberkilometer { get; set; }
        public Guid JobApplicationId { get; set; }
        public virtual JobApplication JobApplication { get; set; }
    }
}
