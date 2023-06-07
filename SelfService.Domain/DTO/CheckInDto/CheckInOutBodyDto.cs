using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.CheckInDto
{
    public class CheckInOutBodyDto
    {
        public string EventType { get; set; }
        public EmployeeLocation EmployeeLocation { get; set; }
    }
}
