using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSMobIndexConfigService.DTO
{
    public class EMSMobilityIndexDto
    {
       public LocationTypeABCDto locationDto { get; set; }
       public PerfomanceEvaluationDto performEvaluationDto { get; set; }
       public DurationOfServiceSiteLocationDto durationOfServiceSiteDto { get; set; }
       public CommitmentAndDisciplineDto commitAndDisciplineDto { get; set; }
       public DurationOfServiceZatcaDto durationOfServiceZatcaDto { get; set; }
    }
    public class LocationTypeABCDto
    {
        public int locTypeAValue { get; set; }
        public int locTypeBValu { get; set; }
        public int locTypeCValue { get; set; }
    }
    public class PerfomanceEvaluationDto
    {
        public int perfomEvalRateOneValue { get; set; }
        public int perfomEvalRateTwoValue { get; set; }
        public int perfomEvalRateThreeValue { get; set; }
        public int perfomEvalRateFourValue { get; set; }
        public int perfomEvalRateFiveValue { get; set; }
    }
    public class DurationOfServiceSiteLocationDto
    {
        public int durationTheServiceSiteLessFiveValue { get; set; }
        public int durationTheServiceSiteUpFiveValue { get; set; }
        public int durationTheServiceSiteUpEightValue { get; set; }
    }
    public class CommitmentAndDisciplineDto
    {
        public int commitAndDisciplineOneValue { get; set; }
        public int commitAndDisciplineTwoValue { get; set; }
        public int commitAndDisciplineThreeValue { get; set; }
    }
    public class DurationOfServiceZatcaDto
    {
        public int durationTheServiceZatcaLessFiveValue { get; set; }
        public int durationTheServiceZatcaUpFiveValue { get; set; }
        public int durationTheServiceZatcaUpEightValue { get; set; }
    }
   
}
