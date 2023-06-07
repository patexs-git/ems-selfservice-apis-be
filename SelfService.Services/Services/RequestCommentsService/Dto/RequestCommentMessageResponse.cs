using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.RequestCommentsService.Dto
{
    public class RequestCommentMessageResponse
    {
        public List<RequestCommentDto> Comments { get; set; }
        public bool isWhiteListed { get; set; }
      
    }
}
