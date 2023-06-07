using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static ServiceStack.LicenseUtils;
using Youxel.Entities;
using Newtonsoft.Json;

namespace SelfService.Services.Services.HandoverChecklistConfigurationService.Dto
{
    public class AddHandoverChecklistConfigurationDto : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get ; set ; }
        //[Required]
        //[MinLength(1, ErrorMessage = "Task Name can't be less than 1")]
        //[MaxLength(100, ErrorMessage = "Task Name can't be more than 100")]
        //[SwaggerSchema("Task Name English")]
        [JsonProperty("handoverTaskNameEn")]
        public string TaskNameEn { get; set; }
        //[Required]
        //[MinLength(1, ErrorMessage = "Task Name can't be less than 1")]
        //[MaxLength(100, ErrorMessage = "Task Name can't be more than 100")]
        //[SwaggerSchema("Task Name English")]
        [JsonProperty("handoverTaskNameAr")]
        public string TaskNameAr { get; set; }
    }

}
