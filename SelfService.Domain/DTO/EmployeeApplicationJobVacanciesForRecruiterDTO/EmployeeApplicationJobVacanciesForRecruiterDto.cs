using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmployeeApplicationJobVacanciesForRecruiterDTO
{
  public  class EmployeeApplicationJobVacanciesForRecruiterDto
    {
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        public double InternalJobScoring { get; set; }
        public double SpecialCaseScoring { get; set; }
        public double TieBreakScoring { get; set; }
        public double TotalScore
        {
            get
            {
                return (InternalJobScoring + SpecialCaseScoring);
            }
        }
        public bool? IsMatch { get; set; }
        public Guid RequestId { get; set; }
    }
}
