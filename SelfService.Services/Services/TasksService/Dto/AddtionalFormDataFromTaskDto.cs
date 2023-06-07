using Newtonsoft.Json;
using SelfService.Domain.DTO;
using System.Collections.Generic;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class AddtionalFormDataFromTaskDto
    {
        [JsonProperty("Payload")]
        public List<InitiateRequestDto> Payload { get; set; }
        [JsonProperty("Comment")]
        public string Comment { get; set; }
        [JsonProperty("AddtionalFormCode")]
        public string AddtionalFormCode { get; set; }
        [JsonProperty("AdditionalDataEditableLevel")]
        public string AdditionalDataEditableLevel { get; set; }
    }
}
