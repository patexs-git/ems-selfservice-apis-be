using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.CompensationConfigDto
{
   public class CompensationConfigDto
    {
        [JsonProperty("fileId")]
        public Guid AttatchId { get; set; }
        [JsonProperty("url")]
        public string Url { get; set; }
        [JsonProperty("fileName")]
        public string FileName { get; set; }
        [JsonProperty("createdBy")]
        public string CreatedByName { get; set; }
        [JsonProperty("createdDate")]
        public DateTime? CreatedDate { get; set; }

    }
}
