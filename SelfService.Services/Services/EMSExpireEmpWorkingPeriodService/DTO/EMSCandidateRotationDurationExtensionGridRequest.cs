using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO
{
    public class EMSCandidateRotationDurationExtensionGridRequest
    {
        [JsonIgnore]
        public string UserId { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
    }
}
