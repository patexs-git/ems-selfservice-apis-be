using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Youxel.Entities;
using static ServiceStack.LicenseUtils;

namespace SelfService.Services.Services.SpecialCaseScoringConfigurationService.Dto
{
    public class AddSpecialCaseScoringConfigurationDto: IEntityDto<Guid?>
    {
        public Guid? Id { get ; set; }
        
        //[Required]
        //[MinLength(1, ErrorMessage = "Score can't be less than 1")]
        //[MaxLength(100, ErrorMessage = "Score can't be more than 100")]
        [SwaggerSchema("Score")]
        public int Score { get; set; }

        //[Required]
        //[MinLength(1, ErrorMessage = "Case Category Name can't be less than 1")]
        //[MaxLength(100, ErrorMessage = "Case Category Name can't be more than 100")]
        [SwaggerSchema("Case Category Name English")]
        public string CaseCategoryNameEn { get; set; }

        //[Required]
        //[MinLength(1, ErrorMessage = "Case Category Name can't be less than 1")]
        //[MaxLength(100, ErrorMessage = "Case Category Name can't be more than 100")]
        [SwaggerSchema("Case Category Name Arabic")]
        public string CaseCategoryNameAr { get; set; }
        public int Countrow { get; set; }

    }
}
