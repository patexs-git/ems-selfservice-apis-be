using System.Collections.Generic;

namespace SelfService.Integration.Repositories.NotificationRepository.Dto
{
    public class SendGenericEmailDto
    {
        public Dictionary<string, dynamic> Parameters { get; set; }
        public string TemplateCode { get; set; }
        public string Subject { get; set; }
        public List<string> EmailList { get; set; }
    }
}
