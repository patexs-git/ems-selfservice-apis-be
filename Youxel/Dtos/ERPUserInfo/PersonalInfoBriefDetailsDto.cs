using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Dtos.ERPUserInfo
{
    public class PersonalInfoBriefDetailsDto
    {
        [JsonProperty("effectiveDate")]
        public string EffectiveDate { get; set; }

        [JsonProperty("secondNationality")]
        public SecondNationalityDto secondNationality { get; set; }

        [JsonProperty("nativePreferredLang")]
        public NativePreferredLangDto nativePreferredLang { get; set; }

        [JsonProperty("salutation")]
        public string salutation { get; set; }

        [JsonProperty("nameEn")]
        public NameENDto name { get; set; }

        [JsonProperty("nameAr")]
        public NameArDto nameArabic { get; set; }


    }
}
