using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.JobApplication.Dto
{
   public class UpdateScoringEngineDTO
    {
        public string requestId { get; set; }
        public string vacancyRequestId { get; set; }
        public float? specialCaseScore { get; set; }
        public float? internalJobScore { get; set; }



        public float? interviewScore { get; set; }
        public float? assessmentScore { get; set; }

        public float? tieBreakScore { get; set; }
    }
}
