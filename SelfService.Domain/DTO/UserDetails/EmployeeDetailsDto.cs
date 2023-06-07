namespace SelfService.Domain.DTO.UserDetails
{
    public class EmployeeDetailsDto
    {
        public EmployeeDetailsDto()
        {
            EmploymentInfo = new EmploymentInfo();
            PersonalInfo = new PersonalInfo();
        }

        public EmploymentInfo EmploymentInfo { get; set; }
        public PersonalInfo PersonalInfo { get; set; }
    }

    public class PersonalInfo
    {
        public string FullName { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string  PersonId { get; set; }
        public string EmployeeNumber { get; set; }
        public string ImageUrl { get; set; }
        public string Department { get; set; }
    }

    public class EmploymentInfo
    {
        public string Grade { get; set; }
    }
}