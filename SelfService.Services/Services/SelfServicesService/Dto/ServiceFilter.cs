using System;
using Swashbuckle.AspNetCore.Annotations;

namespace SelfService.Services.Services.SelfServicesService.Dto
{
    public class ServiceFilter
    {
        [SwaggerSchema("Searching by Service name")]
        public string ServiceName { get; set; }
        [SwaggerSchema("Searching by Service code")]
        public string ServiceCode { get; set; }
        [SwaggerSchema("Searching by Display Service name")]
        public string DisplayServiceName { get; set; }

        [SwaggerSchema("Searching by Service ID")]
        public Guid? ServiceId { get; set; }

        [SwaggerSchema("Searching by Category ID")]
        public Guid? CategoryId { get; set; }

        [SwaggerSchema("Searching by Sub Category ID")]
        public Guid? SubCategoryId { get; set; }

        [SwaggerSchema("Searching by Service status")]
        public bool? IsActive { get; set; }

        [SwaggerSchema("Searching by Parent Services")]
        public bool? HasSubService { get; set; }

    }
}