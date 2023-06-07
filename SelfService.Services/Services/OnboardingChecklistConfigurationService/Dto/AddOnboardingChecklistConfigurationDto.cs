using Newtonsoft.Json;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Youxel.Entities;
using static ServiceStack.LicenseUtils;

namespace SelfService.Services.Services.OnboardingChecklistConfigurationService.Dto
{
    public class AddOnboardingChecklistConfigurationDto : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get ; set ; }
        //[Required]
        //[MinLength(1, ErrorMessage = "Task Name can't be less than 1")]
        //[MaxLength(100, ErrorMessage = "Task Name can't be more than 100")]
        //[SwaggerSchema("Task Name English")]
        [JsonProperty("onboardingTaskNameEn")]
        public string TaskNameEn { get; set; }
        //[Required]
        //[MinLength(1, ErrorMessage = "Task Name can't be less than 1")]
        //[MaxLength(100, ErrorMessage = "Task Name can't be more than 100")]
        //[SwaggerSchema("Task Name English")]
        [JsonProperty("onboardingTaskNameAr")]
        public string TaskNameAr { get; set; }
    }
}
