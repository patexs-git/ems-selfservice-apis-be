using System;
using System.Collections.Generic;
using Youxel.Entities;

namespace SelfService.Services.Services.RequestCommentsService.Dto
{
    public class AddRequestCommentDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public string RequestId { get; set; }
        public string Comment { get; set; }
        public bool IsPrivate { get; set; }
        //public bool? NewRemedy { get; set; }
        public virtual List<AddRequestCommentAttachmentDto> Attachments { get; set; } = new List<AddRequestCommentAttachmentDto>();
    }
}
