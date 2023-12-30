using SelfService.Services.Services.RequestServices.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.RequestServices.validators.Dto
{
    public class ReportingViolationFormDto
    {
        public bool isShowMyData { get; set; }
        public string employeeName { get; set; }
        public string mobileNumber { get; set; }
        public string email { get; set; }
        public DropDownDto reportingType { get; set; }
        public DropDownDto report_businessUnitName { get; set; }
        public DropDownDto report_divisionName { get; set; }
        public DropDownDto report_departmentName { get; set; }
        public DropDownDto location { get; set; }
        public DropDownDto subLocation { get; set; }
        public string reportingDetails { get; set; }
        public Attachments attachments { get; set; }
    }
}
