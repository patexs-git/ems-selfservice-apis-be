using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Integration.Repositories.NotificationRepository.Dto
{
   public class SendDelegateMailRequest
    {
        public string TemplateCode { get; set; }
        public List<string> Emails { get; set; }
        public PayLoad PayLoad { get; set; }
        public LeavePayload LeavePayload { get; set; }
        public DelegatePayload DelegatePayload { get; set; }
    }
  
   public class Attachment
   {
       public string FileContent { get; set; }
       public string FileName { get; set; }
   }

   public class PayLoad
   {
       public string FirstNameAr { get; set; }
       public string FirstNameEn { get; set; }
       public string Subject { get; set; }
       public List<Attachment> Attachments { get; set; }
   }

   public class LeavePayload
   {
       public string LeaveNameEn { get; set; }
       public string LeaveNameAr { get; set; }
       public string RequestId { get; set; }
       public string Subject { get; set; }
   }

   public class DelegatePayload
   {
       public string DelegateNameEn { get; set; }
       public string DelegateNameAr { get; set; }
       public string From { get; set; }
       public string To { get; set; }
       public string Subject { get; set; }
   }
}
