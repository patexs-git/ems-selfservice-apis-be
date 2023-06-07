using System;
using System.Collections.Generic;
using SelfService.Domain.DTO.UserDetails;

namespace SelfService.Services.Services.RequestCommentsService.Dto
{
    public class AddRequestCommentWithEmployeeDto
    {
        public Guid? Id { get; set; }
        public Guid RequestId { get; set; }
        public string Comment { get; set; }
        public bool IsPrivate { get; set; }
        public CacheEmployeeDto Employee { get; set; }
        public virtual List<AddRequestCommentAttachmentDto> Attachments { get; set; } = new List<AddRequestCommentAttachmentDto>();
    }
}
