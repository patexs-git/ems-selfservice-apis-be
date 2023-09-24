using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EmployeesJobTitle
    {
        [JsonProperty("jobcode")]
        public string Jobcode { get; set; }
        [JsonProperty("positionname_ar")]
        public string JobTitleAr { get; set; }
        [JsonProperty("positionname_en")]
        public string JobTitleEn { get; set; }
    }

    public class EmployeesJobTitleResponse
    {
        [JsonProperty("employeesJobTitles")]
        public List<EmployeesJobTitle> EmployeesJobTitles { get; set; }
    }

    //public class EmployeesJobTitleResponse
    //{
    //    [JsonProperty("response")]
    //    public Response Response { get; set; }

    //    [JsonProperty("errors")]
    //    public List<object> Errors { get; set; }
    //}
}
