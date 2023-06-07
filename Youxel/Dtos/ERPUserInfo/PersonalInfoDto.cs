using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Youxel.Dtos.ERPUserInfo
{
   public class PersonalInfoDto
    {
        public string EffectiveDate { get; set; }
        public string userId { get; set; }

        [JsonProperty("name")]
        public NameENDto name { get; set; }

        [JsonProperty("nameArabic")]
        public NameArDto nameArabic { get; set; }
        public string username { get; set; }
        public string nationalId { get; set; }

        [JsonProperty("salutation")]
        public SalutationDto salutation { get; set; }

        [JsonProperty("maritalStatus")]
        public MaritalStatusDto maritalStatus { get; set; }

        [JsonProperty("nationality")]
        public NationalityDto nationality { get; set; }
        public string gender { get; set; }

        [JsonProperty("religion")]
        public ReligionDto religion { get; set; }

        [JsonProperty("secondNationality")]
        public SecondNationalityDto secondNationality { get; set; }
        
        [JsonProperty("nativePreferredLang")]
        public NativePreferredLangDto NativePreferredLang { get; set; }
    }
}
