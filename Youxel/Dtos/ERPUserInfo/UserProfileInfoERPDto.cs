using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Youxel.Dtos.ERPUserInfo
{
   public class UserProfileInfoERPDto
    {
        [JsonProperty("header")]
        public HeaderDto header { get; set; }

        [JsonProperty("data")]
        public DataDto data { get; set; }
    }
}
