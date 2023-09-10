using SelfService.Domain.DTO;
using SelfService.Services.Common.Dtos;
using SelfService.Services.Services.RequestServices.Dto;
using System;

namespace SelfService.Services.Services.TasksService.Dto
{
    public class TaskPagedList
    {
        public string Id { get; set; }
        public string Platform { get; set; }
        public bool? IsOwner { get; set; }
        public string RequestId { get; set; }
        public Employee Employee { get; set; }
        public string ServiceName { get; set; }
        public string Assignee { get; set; }
        public string BusinessServiceName { get; set; }
        public string ItRequestId { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsRead { get; set; }
        public StatusDto Status { get; set; }
        public int DaysRequested { get; set; }
        public DateTime? CreatedDate { get; set; }
        public PendingOnDto RequestPendingOn { get; set; }
        public bool IsImportant { get; set; }
        public RequestPagedList Request { get; set; }
        public Guid? TakenActionId { get; set; }
        public string ActionCode { get; set; }

        public DateTime? DueDate { get; set; }
        public int? NumberOfDays { get; set; }
        public string Action { get; set; }
        public DateTime? EscalationDueDate { get; set; }
        public int? EscalationNumberOfDays { get; set; }
        public string EscelationAction { get; set; }

    }

    public class TaskPagedQueryList
    {
        public string Id { get; set; }
        public string Platform { get; set; }
        public bool? IsOwner { get; set; }
        public string Assignee { get; set; }
        public string BusinessServiceName { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsRead { get; set; }
        public int DaysRequested { get; set; }
        public Guid? TakenActionId { get; set; }
        public string ActionCode { get; set; }

        public DateTime? DueDate { get; set; }
        public int? NumberOfDays { get; set; }
        public string Action { get; set; }
        public DateTime? EscalationDueDate { get; set; }
        public int? EscalationNumberOfDays { get; set; }
        public string EscelationAction { get; set; }

        public string RequestId { get; set; }
        public string EmpId { get; set; }
        public string EmpPersonId { get; set; }
        public string EmpName { get; set; }
        public string EmpPhoto { get; set; }
        public string EmpEmail { get; set; }
        public string EmpDepartment { get; set; }
        public string EmpPosition { get; set; }
        public string EmpDomain { get; set; }

        public long? StatusId { get; set; }
        public string StatusNameEn { get; set; }
        public string StatusNameAr { get; set; }
        public string StatusName { get; set; }
        public string StatusCode { get; set; }
        public string StatusColor { get; set; }


        public Guid? PendingOnId { get; set; }
        public string PendingOnName { get; set; }
        public string PendingOnCode { get; set; }

        public string ServiceName { get; set; }
        public string ServiceImage { get; set; }
        public string DisplayServiceName { get; set; }
        public string ItRequestId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool? IsRequestAgain { get; set; }
        public string PageCode { get; set; }
        public string LeaveRequestId { get; set; }
        public string ActiveBpmTaskId { get; set; }
        public bool IsImportant { get; set; }

    }
}
