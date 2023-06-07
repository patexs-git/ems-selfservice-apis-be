using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Youxel.Dtos.ERPUserInfo
{
   public class JobInfoDto
    {
        public string employeeClass { get; set; }

        [JsonProperty("contactInfo")]
        public ContactInfoDto contactInfo { get; set; }
        public string hireDate { get; set; }
        public string locale { get; set; }
        public bool isFulltimeEmployee { get; set; }

        [JsonProperty("employeeStatus")]
        public EmployeeStatusDto employeeStatus { get; set; }

        [JsonProperty("location")]
        public LocationDto location { get; set; }

        [JsonProperty("position")]
        public PositionDto position { get; set; }

        public string payScaleLevel { get; set; }

        [JsonProperty("department")]
        public DepartmentDto department { get; set; }

        [JsonProperty("division")]
        public DivisionDto division { get; set; }

        [JsonProperty("businessUnit")]
        public BusinessUnitDto businessUnit { get; set; }

    }
}
