using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSFlowsDashboardService.DTO
{
    public class FlowsBasedGradeResponse
    {
        [JsonProperty("gradeAr")]
        public string GradeAR { get; set; }
        [JsonProperty("gradeEn")]
        public string GradeEN { get; set; }
        [JsonProperty("countReqs")]
        public int? CountOfReuqests { get; set; }
    }
}
