using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.SmartMatchDailyNotificationsDto
{
   public class SmartMatchDailyNotificationDetailsDto
    {
        public string JobeUrl { get; set; }
        public string Competency { get; set; }
        public EducationDto Education { get; set; }
        public SectoreDto Sectore { get; set; }
        public EmpDto Emp { get; set; }
        public JobeTitleDto JobeTitle { get; set; }

    }
    public class EducationDto
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }
    public class SectoreDto
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }
    public class EmpDto
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }
    public class JobeTitleDto
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }
}
