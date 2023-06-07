using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.SystemConfigurationsService.Dto
{
    public class SystemConfigurationDto
    {
        [SwaggerSchema("System Configuration Value En")]
        public string ValueEn { get; set; }
        [SwaggerSchema("System Configuration Value Ar")]
        public string ValueAr { get; set; }
    }

    public class SystemConfigurationKey
    {
        [SwaggerSchema("System Configuration Key")]
        public string Key { get; set; }
    }
}
