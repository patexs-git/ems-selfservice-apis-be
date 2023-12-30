using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Body
{
    public class EmployeeCareerPathMovmentRequest
    {
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
    }
}
