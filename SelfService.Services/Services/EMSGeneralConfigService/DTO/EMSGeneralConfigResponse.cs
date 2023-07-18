using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.GeneralConfigService.DTO
{
    public class EMSGeneralConfigResponse : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get; set; }
        [JsonProperty("minimumGrade")]
        public int MinGrade { get; set; }
        [JsonProperty("maxAssignment")]
        public int MaxNoAssignmentsPerYear { get; set; }
        [JsonProperty("daysBeforeEnd")]
        public int NoDaysBeforeEnd { get; set; }
        [JsonProperty("maxPercentage")]
        public int MaxPercentagePerDept { get; set; }
        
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
