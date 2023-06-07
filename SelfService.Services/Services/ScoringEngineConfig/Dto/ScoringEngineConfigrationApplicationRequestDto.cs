using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.ScoringEngineConfig.Dto
{
    public class ScoringEngineConfigrationApplicationRequestDto
    {
        public List<Location> location { get; set; }
        public List<CommitAndDiscipline> commitAndDiscipline { get; set; }
        public List<DurationOfServiceSite> durationOfServiceSite { get; set; }
        public List<PerfomEvaluation> performEvaluation { get; set; }
    }


    public class CommitAndDiscipline
    {
        public string name { get; set; }
        public string points { get; set; }
    }

    public class DurationOfServiceSite
    {
        public string fromYear { get; set; }
        public string toYear { get; set; }
        public string points { get; set; }
    }

    public class Location
    {
        public string name { get; set; }
        public string points { get; set; }
    }

    public class PerfomEvaluation
    {
        public string name { get; set; }
        public string points { get; set; }
    }


}
