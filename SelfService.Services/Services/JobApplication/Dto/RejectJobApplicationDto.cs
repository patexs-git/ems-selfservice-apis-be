using System;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class RejectJobApplicationDto
    {
        public Guid Id { get; set; }
        public string RejectionReason { get; set; }
    }
}
