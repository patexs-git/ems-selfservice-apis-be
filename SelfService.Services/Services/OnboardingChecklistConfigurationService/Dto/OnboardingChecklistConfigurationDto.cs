using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.OnboardingChecklistConfigurationService.Dto
{
    public class OnboardingChecklistConfigurationDto : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get ; set ; }
        [JsonProperty("onboardingTaskNameEn")]
        public string TaskNameEn { get; set; }
        [JsonProperty("onboardingTaskNameAr")]
        public string TaskNameAr { get; set; }
        //public string ModifiedByName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string CreatedByName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public DateTime? CreatedDate { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string CreatedById { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public DateTime? ModifiedDate { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string ModifiedById { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public bool? IsDeleted { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    }
}
