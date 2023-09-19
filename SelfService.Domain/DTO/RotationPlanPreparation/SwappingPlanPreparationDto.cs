using SelfService.Domain.Enum.EMS;

namespace SelfService.Domain.DTO.RotationPlanPreparation
{
    public class SwappingPlanPreparationDto
    {
        public PlanType PlanType { get; set; }
        public PlanPreparationDDLDto Jobtitle { get; set; }
        public PlanPreparationDDLDto Sector { get; set; }
        public PlanPreparationDDLDto Location { get; set; }
        public string EmployeeId { get; set; }
    }
}
