using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.FileRepository.Dtos
{
    public class Base64ResponseDto
    {
        [JsonProperty("attachmentContent")]
        public string AttachmentContent { get; set; }
        [JsonProperty("attachmentExtension")]
        public string AttachmentExtension { get; set; }
        [JsonProperty("attachmentName")]
        public string AttachmentName { get; set; }
        [JsonProperty("isPublic")]
        public bool IsPublic { get; set; }
    }
}
