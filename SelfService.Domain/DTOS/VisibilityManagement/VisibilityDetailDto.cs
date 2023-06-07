using System.Collections.Generic;
using Swashbuckle.AspNetCore.Annotations;

namespace SelfService.Domain.DTOS.VisibilityManagement
{
    public class VisibilityDetailDto
    {
        [SwaggerSchema("if service visibility categorize with categories, this list will not be null")]
        public IEnumerable<VisibilityCategoryDto> Categories { get; set; }

        [SwaggerSchema("if service visibility categorize with categories, this object will not be null")]
        public VisibilityEmployeeDto Employees { get; set; }
        [SwaggerSchema("if service visibility categorize with categories, this object will not be null")]
        public VisibilityBlackListDto BlackListEmployees { get; set; }
        [SwaggerSchema("if service visibility categorize with categories, this object will not be null")]
        public VisibilityWhiteListDto WhiteListEmployees { get; set; }
    }
}