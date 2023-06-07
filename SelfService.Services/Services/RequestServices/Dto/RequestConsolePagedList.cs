using System;
using Newtonsoft.Json;
using SelfService.Services.Common.Dtos;

namespace SelfService.Services.Services.RequestServices.Dto
{
    public class RequestConsolePagedList
    {
        public string RequestId { get; set; }
        public Employee Employee { get; set; }
        public string ServiceName { get; set; }
        public Guid ServiceId { get; set; }
        public string ServiceImage { get; set; }
        public string DisplayServiceName { get; set; }
        public string ItRequestId { get; set; }
        public bool IsCompleted { get; set; }
        public StatusDto Status { get; set; }
        public int DaysRequested { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public PendingOnDto RequestPendingOn { get; set; }
        public bool? IsRequestAgain { get; set; }
        public string PageCode { get; set; }
        public string LeaveRequestId { get; set; }
        public string ActiveBpmTaskId { get; set; }
        public bool IsImportant { get; set; }
        public string SubmittedRowDataJson { get; set; }
        public string Type { get; set; }
    }
}
