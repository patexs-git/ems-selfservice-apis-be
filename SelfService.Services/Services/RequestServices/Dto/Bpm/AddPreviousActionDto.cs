using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.Dto.Bpm
{
    public class AddPreviousActionDto
    {
        public string OldBpmTaskId { get; set; }
        public string requestId { get; set; }
        public string userEmail { get; set; }
        public string comment { get; set; }
        public string actionCode { get; set; }
        public string pendingOnCode { get; set; }
    }
}
