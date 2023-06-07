using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.DelegateTask
{
    public class DelegateTaskRootRequest
    {
        [JsonProperty("reassignTaskRq")]
        public DelegateTaskRq ReassignTaskRq { get; set; }
    }

}
