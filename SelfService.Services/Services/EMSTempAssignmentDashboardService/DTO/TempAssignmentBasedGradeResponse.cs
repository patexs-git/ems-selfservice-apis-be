using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSTempAssignmentDashboardService.DTO
{
    public class TempAssignmentBasedGradeResponse
    {
        [JsonProperty("gradeAr")]
        public string GradeAR { get; set; }
        [JsonProperty("gradeEn")]
        public string GradeEN { get; set; }
        [JsonProperty("countReqs")]
        public int? CountOfReuqests { get; set; }
    }
}
