using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;

namespace SelfService.Domain.DTO.Attatchment
{
    public class UploadFileRequest
    {
        [JsonProperty("file")]
        public IFormFile File { get; set; }

    }
}
