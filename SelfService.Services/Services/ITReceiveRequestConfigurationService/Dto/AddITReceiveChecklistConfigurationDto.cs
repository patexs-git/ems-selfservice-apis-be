using Newtonsoft.Json;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Youxel.Entities;
using static ServiceStack.LicenseUtils;

namespace SelfService.Services.Services.ITReceiveRequestConfigurationService.Dto
{
    public class AddITReceiveChecklistConfigurationDto : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get; set; }

        //[Required]
        //[MinLength(1, ErrorMessage = "Case Category Name can't be less than 1")]
        //[MaxLength(100, ErrorMessage = "Case Category Name can't be more than 100")]
        //[SwaggerSchema("Case Category Name English")]
        [JsonProperty("caseCategoryNameEn")]

        public string CaseCategoryNameEn { get; set; }

        //[Required]
        //[MinLength(1, ErrorMessage = "Case Category Name can't be less than 1")]
        //[MaxLength(100, ErrorMessage = "Case Category Name can't be more than 100")]
        //[SwaggerSchema("Case Category Name Arabic")]
        [JsonProperty("caseCategoryNameAr")]

        public string CaseCategoryNameAr { get; set; }

    }
}
