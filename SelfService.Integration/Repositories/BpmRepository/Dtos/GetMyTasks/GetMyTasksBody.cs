using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetMyTasks
{
    public class GetMyTasksBody
    {
        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("startIndex")]
        public string StartIndex { get; set; }

        [JsonProperty("endIndex")]
        public string EndIndex { get; set; }
    }
}
