using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.Dto.RequestModel
{
    public class PayloadDetails
    {
        public string name { get; set; }
        public List<object> value { get; set; }
        public string type { get; set; }
        public string label { get; set; }
        public bool multipleValue { get; set; }
    }

    public class MainPayload
    {
        public List<PayloadDetails> payload { get; set; }
        public string formCode { get; set; }
        public int formVersion { get; set; }
        public bool onBehalf { get; set; }
        public bool onBehalfReplace { get; set; }
        public object onBehalfType { get; set; }
        public object createdForUsername { get; set; }
    }
}
