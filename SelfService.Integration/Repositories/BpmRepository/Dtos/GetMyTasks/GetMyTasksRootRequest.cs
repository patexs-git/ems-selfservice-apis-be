using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetMyTasks
{
    public class GetMyTasksRootRequest
    {
        [JsonProperty("getMyInboxRq")]
        public GetMyTasksRq GetMyInboxRq { get; set; }
    }
}
