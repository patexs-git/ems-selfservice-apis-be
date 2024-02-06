using System;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class JobApplicationInterview : Entity
    {
        public DateTime Date { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }
        public string WebexLink { get; set; }
        public string Description { get; set; }
        public Guid JobApplicationId { get; set; }
        public virtual JobApplication JobApplication { get; set; }
        public string MeetingId { get; set; }
    }
}
