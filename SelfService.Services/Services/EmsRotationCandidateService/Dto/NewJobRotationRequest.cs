using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EmsRotationCandidateService.Dto
{
    public class NewJobRotationRequest
    {
        public List<string> HRBusinessPartnersList { get; set; }
        public List<string> compensationTeamList { get; set; }
    }
}
