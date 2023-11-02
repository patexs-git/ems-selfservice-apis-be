using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.Dto
{
    public class AuditDto
    {
        public string EventId { get; set; }
        public string ResponseStatusCode { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string EventType { get; set; }
        //public string MachineName { get; set; }
        //public string StartDate { get; set; }
        //public string EndDate { get; set; }
        public string Duration { get; set; }
        //public string RequestStatusCode { get; set; }
        //public string RequestBody { get; set; }
        //public string ResponseBody { get; set; }
        //public string Headers { get; set; }
        public string JsonData { get; set; }
        public DateTime InsertedDate { get; set; }
    }
}
