using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.Attatchment
{
   public class UploadFileInFileManagerResponse
    {
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("success")]
        public string Success { get; set; }
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
        [JsonProperty("result")]
        public List<FileDtoFileInFileManagerResponse> Result { get; set; }
    }
    public class FileDtoFileInFileManagerResponse
    {
        public Guid Id { get; set; }
        public string Url { get; set; }
        public string FileSize { get; set; }
        public string Name { get; set; }
        public bool IsPublic { get; set; }
        public string DocumentType { get; set; }
        public string ContentType { get; set; }
    }
}
