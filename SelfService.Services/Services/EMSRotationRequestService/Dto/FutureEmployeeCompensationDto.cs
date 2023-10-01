using SelfService.Services.InternalServices.CompensationInternalService.Dto;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    public class FutureEmployeeCompensationDto
    {
        public string Grade { get; set; }
        public float BasicSalary { get; set; }
        public string ReasonChangeBasicSalary { get; set; }
        public float TransportationAllowance { get; set; }
        public string ReasonChangeTransportationAllowance { get; set; }
        public float HousingAllowance { get; set; }
        public string ReasonChangeHousingAllowance { get; set; }
        public float K9 { get; set; }
        public string ReasonChangeK9 { get; set; }
        public float FieldPortAllowance { get; set; }
        public string ReasonChangeFieldPortAllowance { get; set; }
        public float DistantLocationAllowance { get; set; }
        public string ReasonChangeDistantLocationAllowance { get; set; }
        public float ReLocationAllowance { get; set; }
        public string ReasonChangeReLocationAllowance { get; set; }
        public float KilosNumber { get; set; }
        public float TotalSalary { get; set; }
    }
}
