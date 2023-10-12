using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmsReport
{
    public class EMSReportRotationResponse
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }
        [JsonProperty("requestDate")]
        public DateTime? RequestDate { get; set; }
        [JsonProperty("pendingOnRoleEn")]
        public string PendingOnRoleEn { get; set; }
        [JsonProperty("pendingOnRoleAr")]
        public string PendingOnRoleAr { get; set; }
        [JsonProperty("requestStatusEn")]
        public string StatusEn { get; set; }
        [JsonProperty("requestStatusAr")]
        public string StatusAr { get; set; }
        [JsonProperty("sectorEn")]
        public string SectorEn { get; set; }
        [JsonProperty("sectorAr")]
        public string SectorAr { get; set; }
        [JsonProperty("effectiveDate")]
        public DateTime EffectiveDate { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("MobilityDirectorActionEn")]
        public String MobilityDirectorActionEn { get; set; }
        [JsonProperty("MobilityDirectorActionAr")]
        public String MobilityDirectorActionAr { get; set; }
        [JsonProperty("MobilityDirectorActionNote")]
        public String MobilityDirectorActionNote { get; set; }
        [JsonProperty("MobilityDirectorActionDate")]
        public DateTime? MobilityDirectorActionDate { get; set; }
        [JsonProperty("hrbpActionAr")]
        public string HrbpActionAr { get; set; }
        [JsonProperty("hrbpActionEn")]
        public string HrbpActionEn { get; set; }
        [JsonProperty("hrbpActionNote")]
        public string HrbpActionNote { get; set; }
        [JsonProperty("hrbpActionDate")]
        public DateTime? HrbpActionDate { get; set; }
        [JsonProperty("compensationTeamActionAr")]
        public string CompensationTeamActionAr { get; set; }
        [JsonProperty("compensationTeamActionEn")]
        public string CompensationTeamActionEn { get; set; }
        [JsonProperty("compensationTeamActionNote")]
        public string CompensationTeamActionNote { get; set; }
        [JsonProperty("compensationTeamActionDate")]
        public DateTime? CompensationTeamActionDate { get; set; }
        [JsonProperty("compensationDirectorActionAr")]
        public string CompensationDirectorActionAr { get; set; }
        [JsonProperty("compensationDirectorActionEn")]
        public string CompensationDirectorActionEn { get; set; }
        [JsonProperty("compensationDirectorActionNote")]
        public string CompensationDirectorActionNote { get; set; }
        [JsonProperty("compensationDirectorActionDate")]
        public DateTime? CompensationDirectorActionDate { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionAr")]
        public string GMOfTalentPerformanceActionActionAr { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionEn")]
        public string GMOfTalentPerformanceActionActionEn { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionNote")]
        public string GMOfTalentPerformanceActionActionNote { get; set; }
        [JsonProperty("gMOfTalentPerformanceActionDate")]
        public DateTime? GMOfTalentPerformanceActionActionDate { get; set; }
        [JsonProperty("gMOfBUActionAr")]
        public string GMOfBUActionAr { get; set; }
        [JsonProperty("gMOfBUActionEn")]
        public string GMOfBUActionEn { get; set; }
        [JsonProperty("gMOfBUActionNote")]
        public string GMOfBUActionNote { get; set; }
        [JsonProperty("gMOfBUActionDate")]
        public DateTime? GMOfBUActionDate { get; set; }
        [JsonProperty("deputyGovernorOfHCActionAr")]
        public string DeputyGovernorOfHCActionAr { get; set; }
        [JsonProperty("deputyGovernorOfHCActionEn")]
        public string DeputyGovernorOfHCActionEn { get; set; }
        [JsonProperty("deputyGovernorOfHCActionNote")]
        public string DeputyGovernorOfHCActionNote { get; set; }
        [JsonProperty("deputyGovernorOfHCActionDate")]
        public DateTime? DeputyGovernorOfHCActionDate { get; set; }
        [JsonProperty("governorActionEn")]
        public string GovernorActionEn { get; set; }
        [JsonProperty("governorActionAr")]
        public string GovernorActionAr { get; set; }
        [JsonProperty("governorActionNote")]
        public string GovernorActionNote { get; set; }
        [JsonProperty("governorActionDate")]
        public DateTime? GovernorActionDate { get; set; }
    }
}
