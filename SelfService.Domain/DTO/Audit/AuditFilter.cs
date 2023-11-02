using SelfService.Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SelfService.Domain.Dto
{
    public class AuditFilter
    {
        public string IdFrom { get; set; }
        public string IdTo { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        [Required]
        public AuditTabel Service { get; set; }
        public string Query { get; set; }
        public string EventType { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string ResponseStatusCode { get; set; }
    }
}
