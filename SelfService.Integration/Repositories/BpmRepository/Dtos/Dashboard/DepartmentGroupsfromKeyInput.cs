using Newtonsoft.Json;
using System;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class DepartmentGroupsfromKeyInput
    {
        [JsonProperty("key")]
        public string key { get; set; }
    }
}
