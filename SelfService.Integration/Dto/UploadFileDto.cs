using SelfService.Domain.Enum;

namespace SelfService.Integration.Dto
{
   public class UploadFileDto
    {
        public byte[] FileBytes { get; set; }
        public string FileName { get; set; }
        public string MimeType { get; set; }
        public string AttachmentExtension { get; set; }
        public bool IsPublic { get; set; }
        public StorageType StorageType { get; set; }
    }
}
