using SelfService.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.Dto.Bpm
{
    public class BpmUpdateRequestActionDto
    {
        public string ServiceName { get; set; }
        public string RequestId { get; set; }
        public string PenidngOnCode { get; set; }
        public string ActionCode { get; set; }
        public string StatusCode { get; set; }
    }
}
