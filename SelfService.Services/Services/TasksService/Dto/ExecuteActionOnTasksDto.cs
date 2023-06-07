using SelfService.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class ExecuteActionOnTasksDto
    {
        public Guid ActionId { get; set; }

        public string UserComment { get; set; }

        public string NextApproval { get; set; }

        public List<BpmTaskDetail> BpmTaskDetails { get; set; }

        public InitiateRequestPayload Payload { get; set; }

        public ICollection<AddTaskAttachmentDto> Attachments { get; set; } = new Collection<AddTaskAttachmentDto>();

    }



    public class BpmTaskDetail
    {

        public string Id { get; set; }

        public bool? IsOwner { get; set; }
    }
}

