using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EMSDynamicRolesVacancyDashboardResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("errorDescription ")]
        public string ErrorDescription { get; set; }

        [JsonProperty("userLevel")]
        public string UserLevel { get; set; }

        [JsonProperty("N3EmailID")]
        public string N3EmailID { get; set; }

        [JsonProperty("N2EmailID")]
        public string N2EmailID { get; set; }

        [JsonProperty("N1EmailID")]
        public string N1EmailID { get; set; }
    }
}
