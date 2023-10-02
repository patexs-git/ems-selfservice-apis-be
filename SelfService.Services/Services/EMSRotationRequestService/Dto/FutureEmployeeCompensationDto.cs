using SelfService.Services.InternalServices.CompensationInternalService.Dto;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    public class FutureEmployeeCompensationDto : AutoFutureEmployeeCompensationDto
    {
        public string ReasonChangeBasicSalary { get; set; }
        public string ReasonChangeTransportationAllowance { get; set; }
        public string ReasonChangeHousingAllowance { get; set; }
        public string ReasonChangeK9 { get; set; }
        public string ReasonChangeFieldPortAllowance { get; set; }
        public string ReasonChangeDistantLocationAllowance { get; set; }
        public string ReasonChangeReLocationAllowance { get; set; }
    }
}
