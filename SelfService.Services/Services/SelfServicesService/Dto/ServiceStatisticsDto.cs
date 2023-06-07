using System;
using Swashbuckle.AspNetCore.Annotations;

namespace SelfService.Services.Services.SelfServicesService.Dto
{
    public class ServiceStatisticsDto
    {
        [SwaggerSchema("Service ID / Request type")]
        public Guid ServiceId { get; set; }

        [SwaggerSchema("Request Creation Date")]
        public DateTime? From { get; set; }

        [SwaggerSchema("Request Creation Date")]
        public DateTime? To { get; set; }

        [SwaggerSchema("Request Grievance Type")]
        public string GrievanceType { get; set; }
    }

    public class ServicesWithRequestCountFilterDto
    {
        

        [SwaggerSchema("Request Creation Date")]
        public DateTime? From { get; set; }

        [SwaggerSchema("Request Creation Date")]
        public DateTime? To { get; set; }
    }

    public class ServicesWithRequestCountDto
    { 
       public string Name { get; set; }
       public int  Count { get; set; }
    }

    public class ServicesWithRequestsDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Count { get; set; }
    }
}