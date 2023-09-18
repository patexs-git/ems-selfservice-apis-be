using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMS.Dto
{
    public class EmployeeJobTitleDto
    {
        [JsonProperty("jobTitle")]
        public string JobTitle { get; set; }
        [JsonProperty("jobcode")]
        public string Jobcode { get; set; }
    }
}
