using SelfService.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class ExecuteMultipleActionswithCommentDto
    {
        public Guid ActionId { get; set; }
        public List<string> BpmTaskIds { get; set; }
        public List<RequestsWithComment> Comments { get; set; }
        public bool? IsOwner { get; set; }
        public string NextApproval { get; set; }
        public string UserComment { get; set; }
        public InitiateRequestPayload Payload { get; set; }
        // public InitiateRequestDtoRoot AdditionalFormPayload { get; set; }
        public ICollection<AddTaskAttachmentDto> Attachments { get; set; } = new Collection<AddTaskAttachmentDto>();
    }
    public class RequestsWithComment
    {
        public string RequestId { get; set; }
        public string UserComment { get; set; }
        public bool HrUpdate { get; set; }

    }
}
