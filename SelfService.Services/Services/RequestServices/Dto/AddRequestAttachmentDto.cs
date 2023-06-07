using System;

namespace SelfService.Services.Services.RequestServices.Dto
{
    public class AddRequestAttachmentDto
    {
        public Guid FileId { get; set; }
        public string FileName { get; set; }
        public string Extension { get; set; }
        public string Size { get; set; }
        public bool IsPublic { get; set; }
        public string AttachmentDisplaySize { get; set; }
        public string Description { get; set; }
    }
}
