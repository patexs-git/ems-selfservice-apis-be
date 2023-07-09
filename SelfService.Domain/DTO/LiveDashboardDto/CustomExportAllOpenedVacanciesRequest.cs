using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.LiveDashboardDto
{
    public class CustomExportAllOpenedVacanciesRequest
    {
        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("createdDateFrom")]
        public DateTime? CreatedDateFrom { get; set; }

        [JsonProperty("createdDateTo")]
        public DateTime? CreatedDateTo { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("numColom")]
        public List<int> NumColom { get; set; }

        [JsonIgnore]
        public List<string> dataCustomeLst { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}
