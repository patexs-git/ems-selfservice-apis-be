using Newtonsoft.Json;
using SelfService.Integration.Dto;
using System;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class RequestSearchDto
    {
        public string RequestId { get; set; }
        public Guid? SubCategoryId { get; set; }
        public Guid? MainCategoryId { get; set; }
        public Guid? ServiceId { get; set; }
        public int? PendingDays { get; set; }
        public string PendingOnId { get; set; }
        public string EmployeeId { get; set; }
        public int? StatusId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

    }
    public class RequestSearchChartDto
    {
        public string RequestId { get; set; }
        public Guid? SubCategoryId { get; set; }
        public Guid? MainCategoryId { get; set; }
        public Guid? ServiceId { get; set; }
        public int? PendingDays { get; set; }
        public string PendingOnId { get; set; }
        public string EmployeeId { get; set; }
        public int? StatusId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

    }
    public class RequestSearchToBpm
    {
        [JsonProperty("RequestOrder")]
        public string RequestOrder { get; set; }
        [JsonProperty("CatId")]
        public string? CatId { get; set; }
        [JsonProperty("ParentCatId")]
        public string? ParentCategoryId { get; set; }
        [JsonProperty("ServiceId")]
        public string? ServiceId { get; set; }
        [JsonProperty("pendingDays")]
        public string PendingOnId { get; set; }
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
        [JsonProperty("StatusId")]
        public string? StatusId { get; set; }
        [JsonProperty("dateFrom")]
        public string FromDate { get; set; }
        [JsonProperty("dateTo")]
        public string ToDate { get; set; }

    }
}
