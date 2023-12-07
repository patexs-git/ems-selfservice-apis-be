using SelfService.Domain.Enum.EMS;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;

namespace SelfService.Services.Services.EMSRotationPlanPreparationService.Dto
{
    public class AddPlanPreparationDto
    {
        public PlanType PlanType { get; set; }
        public string PlanPreparationDetails { get; set; }
    }
}
    