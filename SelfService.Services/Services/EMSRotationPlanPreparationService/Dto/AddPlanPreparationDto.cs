using SelfService.Domain.Enum.EMS;

namespace SelfService.Services.Services.EMSRotationPlanPreparationService.Dto
{
    public class AddPlanPreparationDto
    {
        public PlanType PlanType { get; set; }
        public string PlanPreparationDetails { get; set; }
    }
}
