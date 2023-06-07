using System.Collections.Generic;

namespace SelfService.Services.Common.Dtos
{
    public class NotificationMessageDto
    {
        public string EventCode { get; set; }
        public object Payload { get; set; }
    }

    public class CommentMessagePayloadDto
    {
        public string RequestOrder { get; set; }
        public string TaskId { get; set; }
        public List<string> UserEmail { get; set; } = new List<string>();
        public string CommenterNameAr { get; set; }
        public string CommenterNameEn { get; set; }
        public string Comment { get; set; }
    }
}
