using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.Dto.Bpm
{
    public class BpmUpdateRequestStatusDto
    {
        public string requestId { get; set; }
        public string statusCode { get; set; }
    }
}
