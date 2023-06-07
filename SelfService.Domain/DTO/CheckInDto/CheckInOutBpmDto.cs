using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.CheckInDto
{
    public class CheckInOutBpmDto
    {
        public string EventType { get; set; }
        
        public string EventDate { get; set; }
        public string EventTime { get; set; }
        public EmployeeLocation EmployeeLocation { get; set; }
       
        
    }
}
