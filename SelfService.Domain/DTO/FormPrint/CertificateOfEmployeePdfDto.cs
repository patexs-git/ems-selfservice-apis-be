using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.FormPrint
{
 public   class CertificateOfEmployeePdfDto
    {
        public string EmployeeNameAr { get; set; }
        public string EmployeeNameEn { get; set; }
        public string NationalId { get; set; }
        public string position { get; set; }
        public string EmployeeStartDate { get; set; }
        public string TerminationDate { get; set; }
    }
}
