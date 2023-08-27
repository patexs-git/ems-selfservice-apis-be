using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EmsRotationCandidateService.Dto
{
    public class RotationCandidateFilterResponse
    {
        public EmployeeDto[] Employees { get; set; }
        public JobTitleDto[] Jobs { get; set; }
        public LocationDto[] Locations { get; set; }
        public SectorDto[] Sectors { get; set; }
    }
}
