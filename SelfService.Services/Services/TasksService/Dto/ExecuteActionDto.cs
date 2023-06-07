using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using SelfService.Domain.DTO;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class ExecuteActionDto
    {
        public Guid ActionId { get; set; }
        public string BpmTaskId { get; set; }
        public bool? IsOwner { get; set; }
        public string NextApproval { get; set; }
        public string UserComment { get; set; }
        public InitiateRequestPayload Payload { get; set; }
       // public InitiateRequestDtoRoot AdditionalFormPayload { get; set; }
        public ICollection<AddTaskAttachmentDto> Attachments { get; set; } = new Collection<AddTaskAttachmentDto>();
    }

    public class ExecuteActionFromBpmDto
    {
        public Guid ActionId { get; set; }
        public string BpmTaskId { get; set; }
        public bool? IsOwner { get; set; }
        public string NextApproval { get; set; }
        public string UserComment { get; set; }
        public string UserEmail { get; set; }
        public InitiateRequestPayload Payload { get; set; }
        // public InitiateRequestDtoRoot AdditionalFormPayload { get; set; }
        public ICollection<AddTaskAttachmentDto> Attachments { get; set; } = new Collection<AddTaskAttachmentDto>();
    }
}
