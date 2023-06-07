using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.GeneralSettingsConfigService.Dto
{
    public class EditGeneralSettingsConfigDto : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get; set; }
        [JsonProperty("jobVacanciesInCurrnetDept")]
        public float JobVacanciesInCurrnetDept { get; set; }
        [JsonProperty("allowedNumOfJobApplication")]
        public int AllowedNumOfJobApplication { get; set; }
        [JsonProperty("numOfActiveApplicationAtTime")]
        public int NumOfActiveApplicationAtTime { get; set; }
        [JsonProperty("minNumOfCandidates")]
        public int MinNumOfCandidates { get; set; }
        [JsonIgnore]
        public bool IsDeleted { get; set; }=false;
        [JsonIgnore]
        public string ModifiedByName { get; set; }
        [JsonIgnore]
        public string CreatedByName { get; set; }
        [JsonIgnore]
        public DateTime? CreatedDate { get; set; }=DateTime.Now;
        [JsonIgnore]
        public string CreatedById { get; set; }
        [JsonIgnore]
        public DateTime? ModifiedDate { get; set; } 
        [JsonIgnore]
        public string ModifiedById { get; set; }

    }
}
