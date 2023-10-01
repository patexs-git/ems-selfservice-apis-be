namespace SelfService.Services.InternalServices.EMSRotationRequestInternalService.Dto
{
    public class CurrentEmployeeCompensationDto
    {
        public string Grade { get; set; }
        public float BasicSalary { get; set; }
        public float TransportationAllowance { get; set; }
        public float HousingAllowance { get; set; }
        public float K9 { get; set; }
        public float FieldPortAllowance { get; set; }
        public float DistantLocationAllowance { get; set; }
        public float TotalSalary { get; set; }
    }
}
