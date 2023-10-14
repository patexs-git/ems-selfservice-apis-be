using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Dtos;

namespace SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO
{
    public class EMSCandidateRotationDurationExtensionGridRequest
    {
        [JsonIgnore]
        public string UserId { get; set; }
        [JsonIgnore]
        public string Domain { get; set; }
        [JsonIgnore]
        public Language Language { get; set; }
        [JsonIgnore]
        public string UserWithDomain { get { return UserId + Domain; } }
        public int Skip { get; set; }
        public int Take { get; set; }
    }
}
