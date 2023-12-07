using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.ValidateTaskOwner
{
    public class ValidateTaskOwnerBody
    {
        [JsonProperty("taskId")]
        public string TaskId { get; set; }

        [JsonProperty("userEmails")]
        public List<string> UserEmails { get; set; }
    }
}
