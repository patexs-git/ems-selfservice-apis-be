using System;
using SelfService.Domain.DTO.UserDetails;

namespace SelfService.Services.Services.RequestServices.Dto
{
    public class AddRequestAttachmentWithEmployeeDto
    {
        public Guid FileId { get; set; }
        public string FileName { get; set; }
        public string Extension { get; set; }
        public string Size { get; set; }
        public string Description { get; set; }
        public bool IsPublic { get; set; }
        public string AttachmentDisplaySize { get; set; }
        public CacheEmployeeDto Employee { get; set; }
    }
}
