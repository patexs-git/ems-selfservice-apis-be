using System;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.UserDetails;

namespace SelfService.Domain.DTOS.Request
{
    public class AddRequestDto
    {
        public AddRequestDto()
        {
            Employee = new CacheEmployeeDto();
        }
        public bool OnBehalf { get; set; }
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ServiceId { get; set; }
        public string SubmittedRowDataJson { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        public DateTime UpdateRequestDate { get; set; } = DateTime.UtcNow;
        public int StatusId { get; set; } = 1;
        public Guid RequestPendingOnId { get; set; } = Guid.Parse("CE164CCF-3CD9-4C6D-BDD6-FE5D76F2CD3D");
        public CacheEmployeeDto Employee { get; set; }
        public string RequestOrder { get; set; } = " ";
        public bool IsReceived { get; set; } = false;
        public string ViewSubmittedForm { get; set; }
        public InitiateRequestDto[] Payload { get; set; }

    }
}
