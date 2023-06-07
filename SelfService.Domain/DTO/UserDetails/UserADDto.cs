using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.UserDetails
{
    public class UserADDto
    {
        [JsonProperty("fullNameEN")]
        public string FullNameEN { get; set; }

        [JsonProperty("fullNameAR")]
        public string FullNameAR { get; set; }

        [JsonProperty("nationalId")]
        public string NationalId { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("emailAddress")]
        public string EmailAddress { get; set; }

        [JsonProperty("employeeMobileNum")]
        public string EmployeeMobileNum { get; set; }

        [JsonProperty("locationName")]
        public string LocationName { get; set; }

        [JsonProperty("positionEN")]
        public string PositionEN { get; set; }

        [JsonProperty("departmentName")]
        public string DepartmentName { get; set; }

        [JsonProperty("lineMangerEmail")]
        public string LineMangerEmail { get; set; }

        [JsonProperty("lineManagerFullName")]
        public string LineManagerFullName { get; set; }
        [JsonProperty("domain")]
        public string Domain { get; set; }
    }
}
