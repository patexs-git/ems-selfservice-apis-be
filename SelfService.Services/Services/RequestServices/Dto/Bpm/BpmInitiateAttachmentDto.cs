using Newtonsoft.Json;

namespace SelfService.Services.Services.RequestServices.Dto.Bpm
{
    public class BpmInitiateAttachmentDto
    {
        [JsonProperty("fileContent")]
        public string FileContent { get; set; }
        [JsonProperty("fileName")]
        public string FileName { get; set; }
    }
}
