using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Youxel.Dtos.ERPUserInfo
{
   public class GenericProfileDto
    {
        [JsonProperty("personalInfo")]
        public PersonalInfoDto personalInfo { get; set; }

        [JsonProperty("jobInfo")]
        public JobInfoDto jobInfo { get; set; }

        [JsonProperty("managerInfo")]
        public ManagerInfoDto managerInfo { get; set; }

    }
}
