namespace SelfService.Services.InternalServices.CompensationInternalService.Dto
{
    public class GetEmployeeCompensationDto
    {
        public CurrentEmployeeCompensationDto CurrentEmployeeCompensation { get; set; }
        public AutoFutureEmployeeCompensationDto AutoFutureEmployeeCompensation { get; set; }
    }
}
