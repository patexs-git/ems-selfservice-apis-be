using System;

namespace Youxel.Dtos.ChannelsGotTalentVoting
{
    public class ChannelsGotTalentRequestDto
    {
        public Guid Id { get; set; }
        public string RequestOrder { get; set; }
        public string UserEmail { get; set; }
        public string CreatedByUserName { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; }
        public string SubmittedRowDataJson { get; set; }
    }
}
