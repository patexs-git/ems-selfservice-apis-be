using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSRotationSpecialDashboardService.DTO
{
    public class EmployeesRotatedExemptedResponse
    {
        [JsonProperty("totalNoOfEmployees")]
        public int TotalNoOfEmployees { get; set; }
        [JsonProperty("noOfRotatedEmployees")]
        public int? NoOfRotationEmployees { get; set; }
        [JsonProperty("noOfExemptedEmployees")]
        public int NoOfExemptedEmployees { get; set; }
    }
}
