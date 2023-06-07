using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Domain.DTO.Surveys
{
    public class AddSurveyDto
    {
        public string RequestOrder { get; set; }
        public string ServiceNameEn { get; set; }
        public string ServiceNameAr { get; set; }
        public Guid? ServiceId { get; set; }
        public string UserEmail { get; set; }
        public Guid RequestId { get; set; }
    }
}
