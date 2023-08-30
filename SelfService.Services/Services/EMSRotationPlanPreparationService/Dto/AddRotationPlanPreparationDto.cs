using SelfService.Domain.Enum.EMS;

namespace SelfService.Services.Services.EMSRotationPlanPreparationService.Dto
{
    public class AddRotationPlanPreparationDto
    {
        public RotationTypeEnum RotationType { get; set; }
        public string RotationPlanPreparationDetails { get; set; }
    }
}
