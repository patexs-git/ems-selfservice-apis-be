using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Youxel.Dtos.ERPUserInfo
{
   public class DataDto
    {
        [JsonProperty("genericProfile")]
        public GenericProfileDto genericProfile { get; set; }

        [JsonProperty("personalInformation")]
        public PersonalInfoBriefDetailsDto PersonalInfoBriefDetailsDto { get; set; }
    }
}
