using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.DelegationsService.Dto
{
    class SendDelegateEmailMq
    {
        public string eventCode { get; set; }
        public Payload payload { get; set; }
    }

    public class Payload
    {
        public List<string> userEmail { get; set; }
        public string delegatedNameAr { get; set; }
        public string delegatedNameEn { get; set; }
        public string delegateFrom { get; set; }
        public string delegateTo { get; set; }
    }

}
