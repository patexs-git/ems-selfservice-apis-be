using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;

namespace SelfService.Services.Services.IRService
{
   public interface IInquiryService
    {
        Task<ServiceOutput> GetInquiryTopic(string userEmail);
        Task<ServiceOutput> GetInquiry(string InquiryTopicValue);
    }
}
