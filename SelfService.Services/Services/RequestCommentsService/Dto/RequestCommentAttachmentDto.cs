using System;
using Youxel.Entities;

namespace SelfService.Services.Services.RequestCommentsService.Dto
{
    public class RequestCommentAttachmentDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public Guid? FileId { get; set; }
        public string FileName { get; set; }
        public string Url { get; set; }
        public string Extension { get; set; }
        public decimal Size { get; set; }
        public string AttachmentDisplaySize { get; set; }
    }
}
