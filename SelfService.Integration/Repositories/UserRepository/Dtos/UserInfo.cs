using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.UserRepository.Dtos
{
    public class UserInfoResponse
    {
        public string Id { get; set; }
        public string MobileNumber { get; set; }
        public string JoiningDate { get; set; }

        public UserInfoLOV Department { get; set; } = new UserInfoLOV();

        public string TerminationDate { get; set; }

        public UserInfoLOV BusinessUnit { get; set; } = new UserInfoLOV();

        public string CompanyEmail { get; set; }
        public string EmployeeEmail { get; set; }

        public string NationalId { get; set; }

        public string CompanyName { get; set; }

        public string DisplayName { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string FirstNameAr { get; set; }

        public string MiddleNameAr { get; set; }

        public string LastNameAr { get; set; }
        public string ManagerEmail { get; set; }
        public string ManagerId { get; set; }
        public string Username { get; set; }
        public string UserType { get; set; }
        public UserInfoLOV Location { get; set; } = new UserInfoLOV();
    }

    public class UserInfoLOV
    {
        public string Key { get; set; }

        public string Text { get; set; }
    }
}
