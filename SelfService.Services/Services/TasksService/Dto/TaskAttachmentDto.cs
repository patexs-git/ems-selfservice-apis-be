using System;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class TaskAttachmentDto
    {
        public Guid? FileId { get; set; }
        public string FileName { get; set; }
        public string Url { get; set; }
        public string Extension { get; set; }
        public decimal Size { get; set; }
        public string AttachmentDisplaySize { get; set; }
    }
}
