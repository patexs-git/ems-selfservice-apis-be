using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.MobilityEngineConfigurationService.DTO
{
    public class MobilityEngineConfigViolationsDto 
    {
        public Guid Id { get; set; }
        [JsonProperty("employeeCode")]
        public string EmployeeCode { get; set; }
        [JsonProperty("port")]
        public string Port { get; set; }
        [JsonProperty("violation")]
        public DateTime ViolationDate { get; set; }
        [JsonProperty("configurationId")]
        public Guid MobilityEngineConfigurationId { get; set; }

    }
}
