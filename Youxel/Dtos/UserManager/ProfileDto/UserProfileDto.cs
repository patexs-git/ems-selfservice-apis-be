using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Dtos.UserManager.ProfileDto
{
    public class UserProfileDto
    {
        [JsonProperty("userAD")]
        public UserADDto UserAD { get; set; }

        [JsonProperty("user")]
        public UserERPDto UserERP { get; set; }
    }
}
