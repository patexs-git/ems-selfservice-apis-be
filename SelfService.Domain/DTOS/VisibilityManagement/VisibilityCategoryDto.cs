using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SelfService.Entities.Enum;
using Swashbuckle.AspNetCore.Annotations;

namespace SelfService.Domain.DTOS.VisibilityManagement
{
    public class VisibilityCategoryDto
    {
        [SwaggerSchema("Code of Visibility")]
        [EnumDataType(typeof(VisibilityManagementEnum))]
        [JsonConverter(typeof(StringEnumConverter))]
        public VisibilityManagementEnum VisibilityCode { get; set; }

        [SwaggerSchema("Name of Visibility type")]
        public string VisibilityName { get; set; }

        [SwaggerSchema("Value of visibility")] public string VisibilityValue { get; set; }
    }
}