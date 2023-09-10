using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class RotationSpecialDashboardResponse
    {
        [JsonProperty("TotalSatisfactionScore")]
        public string TotalSatisfactionScore { get; set; }
        [JsonProperty("TotalSatisfactionScorePerPort")]
        public List<TotalSatisfactionScorePerPort> TotalSatisfactionScorePerPort { get; set; }
        [JsonProperty("TotalNumberOfEmpolyees")]
        public string TotalNumberOfEmpolyees { get; set; }
        [JsonProperty("TotalNumberOfEmployeesPerPort")]
        public List<TotalNumberOfEmployeesPerPort> TotalNumberOfEmployeesPerPort { get; set; }
        [JsonProperty("TopPreferredPorts")]
        public List<TopPreferredPorts> TopPreferredPorts { get; set; }
        [JsonProperty("DemandandSupplyVariation")]
        public List<DemandandSupplyVariation> DemandandSupplyVariation { get; set; }
    }

    public class TotalSatisfactionScorePerPort
    {
        [JsonProperty("portId")]
        public string PortId { get; set; }
        [JsonProperty("portScore")]
        public string PortScore { get; set; }
    }

    public class TotalNumberOfEmployeesPerPort
    {
        [JsonProperty("portId")]
        public string PortId { get; set; }
        [JsonProperty("portTotalNumOfEmployees")]
        public string PortTotalNumOfEmployees { get; set; }
    }

    public class TopPreferredPorts
    {
        [JsonProperty("portId")]
        public string PortId { get; set; }
        [JsonProperty("portTotalNumOfEmployees")]
        public string PortTotalNumOfEmployees { get; set; }
    }

    public class DemandandSupplyVariation
    {
        [JsonProperty("portId")]
        public string PortId { get; set; }
        [JsonProperty("portVariation")]
        public string PortVariation { get; set; }
    }

}
