using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.SpecialCircuTransferRequestService.Dto
{
   public class SpecialCaseScoringConfigurationFilter
    {
        [JsonProperty("skip")]
        public int Skip { get; set; }

        [JsonProperty("take")]
        public int Take { get; set; }
    }
}
