using System;
using Youxel.Entities;

namespace SelfService.Services.Services.SurveysService.Dto
{
  public  class SurveyDto : IEntityDto<Guid?>
    {
        public Guid? Id { get; set; }
        public string SurveyId { get; set; }
        public Guid? RequestId { get; set; }
        public string TicketId{ get; set; }
        public string RequestOrder { get; set; }
        public long SurveyNumber { get; set; }
        public string ServiceName { get; set; }
        public string SendToEmail { get; set; }
        public string SendToName { get; set; }
        public string SendToPhoto { get; set; }
        public bool IsSubmitted { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int? StatusId { get; set; }
        public string StatusName { get; set; }
        public bool IsSent { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
