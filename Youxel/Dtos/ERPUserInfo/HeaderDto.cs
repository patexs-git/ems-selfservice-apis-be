using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Dtos.ERPUserInfo
{

    public class HeaderDto
    {
        public string RequestID { get; set; }
       
        [JsonProperty("status")]
        public StatusDto Status { get; set; }
    }
}
