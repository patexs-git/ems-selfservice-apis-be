using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class RelativesDeclaration : Entity
    {
        public string EmployeeId { get; set; }
        public string EmployeeEmail { get; set; }
        public string EmployeeName { get; set; }
        public string JobTitle { get; set; }
        public string RelativeRelationshipId { get; set; }
        public string RelativeRelationshipName { get; set; }
        public string Department { get; set; }
        public string Location { get; set; }
        public Guid JobApplicationId { get; set; }
        public virtual JobApplication JobApplication { get; set; }
    }
}
