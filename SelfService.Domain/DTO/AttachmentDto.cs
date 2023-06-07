using System;

namespace SelfService.Domain.DTO
{
    public class AttachmentDto
    {
        public string Url { get; set; }
        public string FileName { get; set; }
        public string Extension { get; set; }
        public string Size { get; set; }
        public Guid? FileId { get; set; }
        public bool IsPublic { get; set; }
        public string AttachmentDisplaySize { get; set; }
    }
}
