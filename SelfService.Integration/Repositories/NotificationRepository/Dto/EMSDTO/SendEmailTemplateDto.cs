using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.NotificationRepository.Dto.EMSDTO
{
  public  class SendEmailTemplateDto
    {
        public string TemplateCode { get; set; }
        public string Subject { get; set; }
        public List<string> Emails { get; set; }
        public Dictionary<string, string> Parameters { get; set; }
        public List<Attachment> attachments { get; set; }
    }
}
