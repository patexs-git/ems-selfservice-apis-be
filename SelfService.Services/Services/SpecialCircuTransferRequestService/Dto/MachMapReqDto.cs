using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.SpecialCircuTransferRequestService.Dto
{
   public class MachMapReqDto
    {
        [JsonProperty("jobTitelId")]
        public string JobTitelId { get; set; }
        [JsonProperty("sectorId")]
        public string SectorId { get; set; }
        [JsonProperty("generalDepId")]
        public string GeneralDepId { get; set; }
        [JsonProperty("depId")]
        public string DepartmentId { get; set; }
        [JsonProperty("divisionId")]
        public string DivisionId { get; set; }
      
    }
}
