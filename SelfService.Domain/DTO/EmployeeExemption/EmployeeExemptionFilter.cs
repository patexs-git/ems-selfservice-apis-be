using System.Collections.Generic;

namespace SelfService.Domain.DTO.EmployeeExemption
{
    public class EmployeeExemptionFilter
    {
        public List<string> EmployeeIds { get; set; }
        public List<string> LocationIds { get; set; }
        public List<string> SectorIds { get; set; }
        public List<string> JobCodes { get; set; }
        public string SearchKeyword { get; set; }
        public int Take { get; set; }
        public int Skip { get; set; }
    }
}
