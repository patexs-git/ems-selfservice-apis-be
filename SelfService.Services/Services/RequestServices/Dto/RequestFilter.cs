using System;
using System.Collections.Generic;
using Swashbuckle.AspNetCore.Annotations;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.RequestServices.Dto
{
    public class RequestFilter : MainFilter
    {
        [SwaggerSchema("Request Id Like (CER-1040)")]
        public string RequestId { get; set; }
        [SwaggerSchema("Service Id (5F635D79-DD63-4BA6-A84D-01BED7ED9E3F)")]
        public Guid? ServiceId { get; set; }
        [SwaggerSchema("Pending On Department Id Like (5F635D79-DD63-4BA6-A84D-01BED7ED9E3F)")]
        public Guid? RequestPendingOnId { get; set; }
        [SwaggerSchema("Start Date Like (2021-02-25)")]
        public DateTime? From { get; set; }
        [SwaggerSchema("End Date Like (2021-02-25)")]
        public DateTime? To { get; set; }
        [SwaggerSchema("Status Id Like (1)")]
        public int? StatusId { get; set; }
        [SwaggerSchema("Status Ids Like [1,2]")]
        public List<int?> StatusIds { get; set; } = new List<int?>();
        [SwaggerSchema("Employee Name Like (Employee Name Arabic Or English)")]
        public string EmployeeName { get; set; }
        [SwaggerSchema("Employee Id Like (123456))")]
        public string EmployeeId { get; set; }
        [SwaggerSchema("This For Un Received Requests At Bpm (true or false)")]
        public bool? IsReceived { get; set; }

        public List<Guid> ServiceList { get; set; }
    }
}
