namespace Youxel.Dtos.IJusoorMiddelwareRequestAndResponse.IJusoorMiddelwareRequest
{
    public class IJusoorMiddelwareResponseHeader
    {
        public string senderId { get; set; }
        public string functionId { get; set; }
        public string messageId { get; set; }
        public string language { get; set; }
        public string userId { get; set; }
        public string channelId { get; set; }
        public string domainId { get; set; }
        public string timestamp { get; set; }
        public string businessServiceName { get; set; }
    }
}