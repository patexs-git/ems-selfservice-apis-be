using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.UserRepository.Dtos
{
    public class EmployeeNLevelDto
    {
        public string status { get; set; }
        public string errorCode { get; set; }
        public string errorDescription { get; set; }
        public string userLevel { get; set; }
        public string n3EmailID { get; set; }
        public string n2EmailID { get; set; }
        public string n1EmailID { get; set; }
    }
}
