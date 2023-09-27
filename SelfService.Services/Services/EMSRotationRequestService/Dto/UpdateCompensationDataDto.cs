using System;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    public class UpdateCompensationDataDto
    {
        public Guid Id { get; set; }
        public string CompensationData { get; set; }
        public bool HasFinancialImpact { get; set; }
    }
}
