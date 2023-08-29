using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EmployeesJobTitle
    {
        [JsonProperty("positionname")]
        public string JobTitle { get; set; }
        [JsonProperty("jobcode")]
        public string Jobcode { get; set; }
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
