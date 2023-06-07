using System.Collections.Generic;
using Swashbuckle.AspNetCore.Annotations;

namespace SelfService.Services.Services.SelfServicesService.Dto
{
    public class StatusObjectDto
    {
        [SwaggerSchema("Name Of Parent Status")]
        public string Name { get; set; }
        [SwaggerSchema("Total Count Of Requests")]
        public long TotalCount { get; set; }
        [SwaggerSchema("Status Color For Requests")]
        public string StatusColor { get; set; }
        [SwaggerSchema("Child Status Requests")]
        public List<StatusBreakDownDto> StatusBreakDown { get; set; } = new List<StatusBreakDownDto>();


    }

    public class StatusBreakDownDto
    {
        [SwaggerSchema("Name Of Child Status")]
        public string Name { get; set; }
        [SwaggerSchema("Count Of Child Status Requests")]
        public long Count { get; set; }
        [SwaggerSchema("Status Code For Requests")]
        public string StatusCode { get; set; }
    }
}
