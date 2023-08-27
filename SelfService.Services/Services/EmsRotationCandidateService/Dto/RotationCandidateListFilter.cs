using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EmsRotationCandidateService.Dto
{
    public class RotationCandidateListFilter
    {
        public string Level { get; set; }
        public string HRBPUser { get; set; }
        public string CompensationUser { get; set; }
        public string RequestOrder { get; set; }
        public string EmployeeId { get; set; }
        public string SectorId { get; set; }
        public string LocationId { get; set; }
        public string JobId { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public bool IsSenBack { get; set; }
    }
}
