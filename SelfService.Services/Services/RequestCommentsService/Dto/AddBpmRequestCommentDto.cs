using System;
using System.Collections.Generic;
using SelfService.Services.Services.RequestCommentsService.Dto.Bpm;

namespace SelfService.Services.Services.RequestCommentsService.Dto
{
    public class AddBpmRequestCommentDto
    {
        public Guid? MessageId { get; set; }
        public string ItRequestId { get; set; }
        public string UserName { get; set; }
        public string Comment { get; set; }
        public bool IsPrivate { get; set; }
        public virtual List<AddBpmRequestCommentAttachmentDto> Attachments { get; set; } = new List<AddBpmRequestCommentAttachmentDto>();
    }
}
