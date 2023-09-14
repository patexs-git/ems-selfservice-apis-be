using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSScoreCriteriaConfigurationService.DTO
{
    public class AddEditCriteriaRequest
    {
        [JsonProperty("id")]
        public Guid? Id { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("score")]
        public decimal Score { get; set; }
        [JsonProperty("employeesSheet")]
        public IFormFile EmployeesSheet { get; set; }
    }
}
