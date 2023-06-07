using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.NotificationRepository.Dto
{
  public  class SendSurveyMailRequest
    {
        public string TemplateCode { get; set; }
        public string Subject { get; set; }
        public string Email { get; set; }
        public string Url { get; set; }
        public string RequestOrder { get; set; }
        public string FirstNameEn { get; set; }
        public string FirstNameAr { get; set; }
    }
}
