using System;
using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetDelegatedTasks
{
    public class GetDelegatedTasksBody
    {
        [JsonProperty("userName")]
        public string UserName { get; set; }
        [JsonProperty("startDate")]
        public DateTime? StartDate { get; set; }
        [JsonProperty("endDate")]
        public DateTime? EndDate { get; set; }
    }
}