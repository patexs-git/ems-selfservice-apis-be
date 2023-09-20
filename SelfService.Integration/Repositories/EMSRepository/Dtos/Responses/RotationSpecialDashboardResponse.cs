using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class RotationSpecialDashboardResponse
    {
        [JsonProperty("numberofEmployees")]
        public numberofEmployees numberofEmployees { get; set; }
        [JsonProperty("satisficationScore")]
        public satisficationScore satisficationScore { get; set; }
        [JsonProperty("satisficationScorePerPort")]
        public List<satisficationScorePerPort> satisficationScorePerPorts { get; set; }
        [JsonProperty("demandAndSupply")]
        public List<demandAndSupply> demandAndSupply { get; set; }
        [JsonProperty("topPreferredPorts")]
        public List<topPreferredPorts> topPreferredPorts { get; set; }
    }
    public class numberofEmployees
    {
        [JsonProperty("noOfEmployees")]
        public string noOfEmployees { get; set; }
    }
    public class satisficationScore
    {
        [JsonProperty("satisfied")]
        public string satisfied { get; set; }
        [JsonProperty("notSatisied")]
        public string notSatisied { get; set; }
    }
    public class satisficationScorePerPort
    {
        [JsonProperty("portId")]
        public string portId { get; set; }
        [JsonProperty("portNameAr")]
        public string portNameAr { get; set; }
        [JsonProperty("portNameEn")]
        public string portNameEn { get; set; }
        [JsonProperty("noOfEmployees")]
        public string noOfEmployees { get; set; }
        [JsonProperty("satisfied")]
        public string satisfied { get; set; }
        [JsonProperty("notSatisfied")]
        public string notSatisfied { get; set; }
    }
    public class demandAndSupply
    {
        [JsonProperty("portId")]
        public string portId { get; set; }
        [JsonProperty("portNameAr")]
        public string portNameAr { get; set; }
        [JsonProperty("portNameEn")]
        public string portNameEn { get; set; }
        [JsonProperty("demand")]
        public string demand { get; set; }
        [JsonProperty("supply")]
        public string supply { get; set; }
    }
    public class topPreferredPorts
    {
        [JsonProperty("portId")]
        public string portId { get; set; }
        [JsonProperty("portNameAr")]
        public string portNameAr { get; set; }
        [JsonProperty("portNameEn")]
        public string portNameEn { get; set; }
        [JsonProperty("noOfEmployees")]
        public string noOfEmployees { get; set; }
        [JsonProperty("satisfied")]
        public string satisfied { get; set; }
        [JsonProperty("notSatisfied")]
        public string notSatisfied { get; set; }
    }

}
