using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.SmartJobMatchNotificationsConfigService.Dto
{
    public class SmartJobMatchNotificationsConfigDto : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get; set; }
        [JsonProperty("diwanInbox")]
        public bool DiwanInbox { get; set; }
        [JsonProperty("email")]
        public bool Email { get; set; }
        [JsonIgnore]
        public bool IsDeleted { get; set; } = false;
        [JsonIgnore]
        public string ModifiedByName { get; set; }
        [JsonIgnore]
        public string CreatedByName { get; set; }
        [JsonIgnore]
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        [JsonIgnore]
        public string CreatedById { get; set; }
        [JsonIgnore]
        public DateTime? ModifiedDate { get; set; } = DateTime.Now;
        [JsonIgnore]
        public string ModifiedById { get; set; }
    }
}
