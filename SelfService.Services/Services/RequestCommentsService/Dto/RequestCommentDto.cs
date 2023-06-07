using System;
using System.Collections.Generic;
using SelfService.Domain.DTO;
using SelfService.Services.Common.Dtos;
using Youxel.Entities;

namespace SelfService.Services.Services.RequestCommentsService.Dto
{
    public class RequestCommentDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public Guid RequestId { get; set; }
        public string Comment { get; set; }
        public long? DaysRequested { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Employee Employee { get; set; }
        public virtual List<RequestCommentAttachmentDto> Attachments { get; set; } = new List<RequestCommentAttachmentDto>();
    }
}
