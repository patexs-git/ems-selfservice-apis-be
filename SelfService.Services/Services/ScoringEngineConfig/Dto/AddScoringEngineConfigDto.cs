using Newtonsoft.Json;
using System;
using Youxel.Entities;

namespace SelfService.Services.Services.ScoringEngineConfig.Dto
{
    public class AddScoringEngineConfigDto : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get; set; } 

        [JsonProperty("scorDetail")]
        public string ScoringEnginConfigDetail { get; set; }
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
        public DateTime? ModifiedDate { get; set; }
        [JsonIgnore]
        public string ModifiedById { get; set; }
    }
}
