using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.ServiceFieldsVisibilityManagement
{
    public class ServiceFieldVisibilityManagementDto
    {
        public Guid ServiceId { get; set; }
        public string FieldId { get; set; }
        public string VisibilityCode { get; set; }
        public string Value { get; set; }
    }
}
