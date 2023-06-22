using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmsReport
{
    public class InternalJobPostingDto
    {
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string EmployeeEmail { get; set; }
        public List<int?> Status { get; set; }
    }
}
