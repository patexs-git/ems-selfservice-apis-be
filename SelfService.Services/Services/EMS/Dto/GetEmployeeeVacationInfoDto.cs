namespace SelfService.Services.Services.EMS.Dto
{
    public class GetEmployeeeVacationInfoDto
    {
        public bool ActiveVacation { get; set; }
        public string EmployeeId { get; set; }
        public string TillDate { get; set; }
    }
}
