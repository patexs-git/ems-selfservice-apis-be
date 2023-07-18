using SelfService.Services.Services.ScoringEngineConfig.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSMobIndexConfigService.DTO
{
    public class EMSMobilityIndexConfiguApplicationRequestDTO
    {
        public List<LocationTypeABC> location { get; set; }
        public List<PerfomanceEvaluation> performEvaluation { get; set; }
        public List<DurationOfServiceSiteLocation> durationOfServiceSite { get; set; }
        public List<CommitmentAndDiscipline> commitAndDiscipline { get; set; }
        public List<DurationOfServiceZatca> durationOfServiceZatca { get; set; }

    }
    public class LocationTypeABC
    {
        public string name { get; set; }
        public string points { get; set; }
    }
    public class PerfomanceEvaluation
    {
        public string name { get; set; }
        public string points { get; set; }
    }
    public class DurationOfServiceSiteLocation
    {
        public string fromYear { get; set; }
        public string toYear { get; set; }
        public string points { get; set; }
    }
    public class CommitmentAndDiscipline
    {
        public string name { get; set; }
        public string points { get; set; }
    }
    public class DurationOfServiceZatca
    {
        public string fromYear { get; set; }
        public string toYear { get; set; }
        public string points { get; set; }
    }
}
