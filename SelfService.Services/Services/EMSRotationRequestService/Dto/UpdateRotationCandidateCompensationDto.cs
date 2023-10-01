using Newtonsoft.Json;
using System;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    public class UpdateRotationCandidateCompensationDto
    {
        public Guid Id { get; set; }
        [JsonProperty("futureCompensation")]
        public FutureEmployeeCompensationDto FutureEmployeeCompensation { get; set; }
    }
}
