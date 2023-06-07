using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.ScoringEngineConfig.Dto
{
    public class ScoringEngineConfigurationsDto
    {
        public LocationFEDto location { get; set; }
        public CommitAndDisciplineFEDto commitAndDiscipline { get; set; }
        public DurationTheServiceSite durationTheServiceSite { get; set; }
        public PerfomEval perfomEval { get; set; }
    }


    public class CommitAndDisciplineFEDto
    {
        public int commitAndDisciplineOneValue { get; set; }
        public int commitAndDisciplineTwoValue { get; set; }
        public int commitAndDisciplineThreeValue { get; set; }
    }

    public class DurationTheServiceSite
    {
        public int durationTheServiceSiteLessFiveValue { get; set; }
        public int durationTheServiceSiteUpFiveValue { get; set; }
        public int durationTheServiceSiteUpEightValue { get; set; }
    }

    public class LocationFEDto
    {
        public int locTypeAValue { get; set; }
        public int locTypeBValu { get; set; }
        public int locTypeCValue { get; set; }
        public int locTypeBValue { get; set; }
    }

    public class PerfomEval
    {
        public int perfomEvalRateOneValue { get; set; }
        public int perfomEvalRateTwoValue { get; set; }
        public int perfomEvalRateThreeValue { get; set; }
        public int perfomEvalRateFourValue { get; set; }
        public int perfomEvalRateFiveValue { get; set; }
    }

}
