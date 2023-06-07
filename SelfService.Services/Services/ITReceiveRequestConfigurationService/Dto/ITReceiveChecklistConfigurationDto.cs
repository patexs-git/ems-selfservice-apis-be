using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Youxel.Entities;

namespace SelfService.Services.Services.ITReceiveRequestConfigurationService.Dto
{
    public class ITReceiveChecklistConfigurationDto : IEntityDto<Guid?>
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
        //public bool? IsDeleted { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string ModifiedByName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string CreatedByName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public DateTime? CreatedDate { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string CreatedById { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public DateTime? ModifiedDate { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        //public string ModifiedById { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    }
}
