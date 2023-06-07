using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.RequestCommentsService.Dto
{
    public class RequestCommentMessageDto
    {
        public string RequestId { get; set; }
        public string UserName { get; set; }
        public string Comment { get; set; }
        public string ItRequestId { get; set; }
        //public bool NewRemedy { get; set; }
        public List<Guid> FileIds { get; set; }
    }
}
