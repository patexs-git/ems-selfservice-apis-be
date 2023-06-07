namespace SelfService.Domain.DTO.Leaves
{
    public class AttachmentResponse
    {
        public AttachmentHeader header { get; set; }
        public AttachmentData data { get; set; }
    }

    public class AttachmentStatus
    {
        public string code { get; set; }
        public string description { get; set; }
    }

    public class AttachmentHeader
    {
        public string requestID { get; set; }
        public AttachmentStatus status { get; set; }
    }

    public class AttachmentData
    {
        public string id { get; set; }
        public string name { get; set; }
        public string content { get; set; }
    }

}