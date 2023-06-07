using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.SpecialCaseScoringConfigurationService.Dto
{
    public class UpdateSpecialCaseScoringConfigurationDto
    {

        [SwaggerSchema("Score")]
        public int Score { get; set; }

        [SwaggerSchema("Case Category Name English")]
        public string CaseCategoryNameEn { get; set; }

        [SwaggerSchema("Case Category Name Arabic")]
        public string CaseCategoryNameAr { get; set; }
        //public int Countrow { get; set; }
    }
}
