using SelfService.Entities.Entities;
using SelfService.Integration.Repositories.BpmRepository.Dtos.TaskAssignee;
using SelfService.Services.Common.Dtos;
using SelfService.Services.Services.SelfServicesService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.DashboardService.Dto
{
    public class RequestResultList
    {
        public GetTaskAssigneeResponse Assignees { get; set; }
        public Employee Requester { get; set; }
        public ServiceDto Service { get; set; }
        public string TicketNo { get; set; }
        public string ServiceName { get; set; }
        public string ServiceImage { get; set; }
        public string DisplayServiceName { get; set; }
        public Guid? RequestId { get; set; }
        public bool? IsCompleted { get; set; }
        public StatusDto Status { get; set; }
        public int? StatusId { get; set; }
        public int DaysRequested { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ActionDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public PendingOnDto RequestPendingOn { get; set; }
        public string ActiveBpmTaskId { get; set; }
    }

    public class RequestSearchResultDto
    {
        public IEnumerable<RequestResultList> requestResultList { get; set; }
        public MainServiceSummaryResponseDto MainServiceSummary { get; set; }
        public List<SubCategoryChart> SubCategoryChart { get; set; }
    }
}
