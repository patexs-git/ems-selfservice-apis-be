using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.LiveDashboardDto
{
    public class CustomExportVacanciesPostedRequest
    {

        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }
       
        [JsonProperty("dateOfPostingFrom")]
        public DateTime? DateOfPostingFrom { get; set; }

        [JsonProperty("dateOfPostingTo")]
        public DateTime? DateOfPostingTo { get; set; }

        [JsonProperty("dateOfCloseFrom")]
        public DateTime? DateOfCloseFrom { get; set; }

        [JsonProperty("dateOfCloseTo")]
        public DateTime? DateOfCloseTo { get; set; }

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
