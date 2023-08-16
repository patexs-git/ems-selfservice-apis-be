using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EMSFillVacancy
{
    public class FillVacancyCandidateFilterDto
    {
        public string RequestOrder { get; set; }
        public int? Skip { get; set; }
        public int? Take { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeJobCode { get; set; }
        public string LocationCode { get; set; }
        public string SectorCode { get; set; }
        public bool? IsSelected { get; set; }
    }
}
