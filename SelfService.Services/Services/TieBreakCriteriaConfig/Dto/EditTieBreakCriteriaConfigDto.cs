using Newtonsoft.Json;
using System;
using Youxel.Entities;

namespace SelfService.Services.Services.TieBreakCriteriaConfig.Dto
{
    public class EditTieBreakCriteriaConfigDto : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get; set; }

        [JsonProperty("tieBreakDetail")]
        public string TieBreakCriteriaConfigDetail { get; set; }

        [JsonProperty("totalPerYearEx")]
        public float TotalPercentageYearOfExperienceInZatca { get; set; }

        [JsonProperty("totalPerlevelEducation")]
        public float TotalPercentageOfLevelEducation { get; set; }

        [JsonProperty("averagePerformance")]
        public float AveragePercentagePerformanceLastTwoYear { get; set; }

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
