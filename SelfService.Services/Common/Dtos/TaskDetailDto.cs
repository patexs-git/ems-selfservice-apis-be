using System;
using System.Collections.Generic;
using SelfService.Integration.Repositories.FormRepository.Dtos.FormView;
using SelfService.Services.Services.TasksService.Dto;
using ServiceStack;

namespace SelfService.Services.Common.Dtos
{
    public class TaskDetailDto
    {
        public Guid Id { get; set; }
        public string BpmTaskId { get; set; }
        public string ItRequestId { get; set; }
        public bool? IsReopenAllowed { get; set; }
        public string TaskOnUserName { get; set; }
        public string TaskOnUserJobTitle { get; set; }
        public string TaskOnUserDepartmentName { get; set; }
        public string TaskOnUserPhoto { get; set; }
        public string TaskOnUserEmail { get; set; }
        public string TaskOnUserDomain { get; set; }
        public bool? IsOwner { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public string Comment { get; set; }
        public bool IsCommentPrivate { get; set; }
        public bool? IsCompleted { get; set; }
        public string AdditionalDataEditableLevel { get; set; }
        public Entities.Enum.System? System { get; set; }
        public ActionDto TakenAction { get; set; }
        public string TaskSubmittedRowDataJson { get; set; }
        public TaskSubmittedRowDataJsonDto TaskSubmittedRowDataJsonValue { get; set; }
        public List<TaskAttachmentDto> Attachments { get; set; } = new List<TaskAttachmentDto>();
    }
}
