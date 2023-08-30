using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.EmsReport
{
    public class EMSReportRotationExtentionDashDto
    {
        public Guid Id { get; set; }
        public string RequestOrder { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? EnrollDate { get; set; }
        public string CurrentSectorId { get; set; }
        public string CurrentSectorEn { get; set; }
        public string CurrentSectorAr { get; set; }
        public string CurrentGeneralDepartmentEn { get; set; }
        public string CurrentGeneralDepartmentAr { get; set; }
        public string CurrentLocationEn { get; set; }
        public string CurrentLocationAr { get; set; }
        public string CurrentLineManager { get; set; }
        public string CurrentJobCode { get; set; }
        public DateTime? ExtensionDate { get; set; }
        public string Justification { get; set; }
        public Guid? RequestId { get; set; }
        public string CurrentGradeId { get; set; }
        public string CurrentGradeEn { get; set; }
        public string CurrentGradeAr { get; set; }
        public int StatusId { get; set; }
        public string CurrentJobNameEn { get; set; }
        public string CurrentJobNameAr { get; set; }
    }
}
