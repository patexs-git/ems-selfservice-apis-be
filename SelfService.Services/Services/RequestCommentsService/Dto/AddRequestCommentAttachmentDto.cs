using System;
using Youxel.Entities;

namespace SelfService.Services.Services.RequestCommentsService.Dto
{
    public class AddRequestCommentAttachmentDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public Guid FileId { get; set; }
        public string FileName { get; set; }
        public string Extension { get; set; }
        public string Size { get; set; }
        public bool IsPublic { get; set; }
        public string AttachmentDisplaySize { get; set; }
    }
}
