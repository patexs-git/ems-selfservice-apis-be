using SelfService.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class ExecuteActionForRequestsDto
    {
        public Guid ActionId { get; set; }

        public string UserComment { get; set; }

        public List<Guid> RequestIds { get; set; }

        public InitiateRequestPayload Payload { get; set; }

        public ICollection<AddTaskAttachmentDto> Attachments { get; set; } = new Collection<AddTaskAttachmentDto>();
    }
}
