using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.EMSScoreCriteriaConfigurationService.DTO
{
    public class CriteriaList : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get; set; }
        [JsonProperty("criteriaName")]
        public string Name { get; set; }
        [JsonProperty("criteriaScore")]
        public decimal Score { get; set; }
        [JsonProperty("sheetId")]
        public Guid? SheetId { get; set; }
        [JsonProperty("sheetUrl")]
        public string SheetUrl { get; set; }
        [JsonProperty("sheetName")]
        public string SheetName { get; set; }
    }
}
