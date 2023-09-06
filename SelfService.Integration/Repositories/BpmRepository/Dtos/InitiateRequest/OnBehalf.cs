using SelfService.Entities.Enum;
using System;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.InitiateRequest
{
    public class OnBehalf
    {
        public string RequestBy { get; set; }
        public string RequestId { get; set; }
        public string ServiceName { get; set; }
        public string RequesterName { get; set; }
        public DateTime RequestDate { get; set; }
        public string SupportRepesentative { get; set; }
        public string PendingOn { get; set; }
        public string RequestStatusAr { get; set; }
        public string RequestStatusEn { get; set; }
        public OnBehalfType OnBehalfType { get; set; }
    }
}
