using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmployeeApplicationJobVacanciesForRecruiterDTO
{
  public  class EmployeeApplicationForRecruiterDto
    {
        public int TotalCount { get; set; }
        public List<EmployeeApplicationJobVacanciesForRecruiterDto> EmpAppList { get; set; }
    }
}
