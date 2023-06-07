using System;

namespace SelfService.Services.Services.TasksService.Dto.Bpm
{
    public class AddBpmTaskAttachmentDto
    {
        public Guid? TaskId { get; set; }
        public string AttachmentContent { get; set; }
        public string AttachmentName { get; set; }
        public string AttachmentExtension { get; set; }
    }
}
