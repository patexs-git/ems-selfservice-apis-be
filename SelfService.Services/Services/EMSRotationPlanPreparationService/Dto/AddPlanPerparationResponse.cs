using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSRotationPlanPreparationService.Dto
{
    public class AddPlanPerparationResponse
    {
        [JsonProperty("Id")]

        public Guid Id { get; set; }  
        [JsonProperty("fileName")]

        public string FileName { get; set; }  
    }
}
