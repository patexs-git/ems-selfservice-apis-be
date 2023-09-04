using System;
using Newtonsoft.Json;
using SelfService.Entities.Consts;
using SelfService.Entities.Entities;
using SelfService.Services.Common.Dtos;
using SelfService.Services.Services.SelfServicesService.Dto;

namespace SelfService.Services.Services.RequestServices.Dto
{
    public class RequestPagedList
    {
        public string RequestId { get; set; }
        public string Platform { get; set; }
        public Employee Employee { get; set; }
        public string ServiceName { get; set; }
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
        public ServiceDto ServiceDto { get; set; }
    }
    public class RequestPagedQueryList
    {
        public string RequestId { get; set; }
        public string Platform { get; set; }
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
        public bool? IsCompleted { get; set; }
        public int DaysRequested { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool? IsRequestAgain { get; set; }
        public string PageCode { get; set; }
        public string LeaveRequestId { get; set; }
        public string ActiveBpmTaskId { get; set; }
        public bool IsImportant { get; set; }
    }
    public class RequestPagedListInExcel
    {
        public string RequestId { get; set; }
        public string Employee { get; set; }
        public string ServiceName { get; set; }
        public string DisplayServiceName { get; set; }
        public string ItRequestId { get; set; }
        public bool IsCompleted { get; set; }
        public string Status { get; set; }
        public int DaysRequested { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string RequestPendingOn { get; set; }
    }

    public class SavingDeductionRequestPagedList : RequestPagedListInExcel
    {
        public string EmployeeId { get; set; }
        public string SavingType { get; set; }
        public string EffectiveDate { get; set; }
    }
    public class ChangeHRPolicyRequestPagedList
    {
        public Guid Id { get; set; }
        public string RequestId { get; set; }
        public string FormCode { get; set; }
        public int? FormVersion { get; set; }
        [JsonIgnore]
        public object ViewForm { get; set; }
        public ChangeHRPolicyValuesDto Controls { get; set; }
        public Employee Employee { get; set; }
        //public string ServiceName { get; set; }
        //public string ServiceImage { get; set; }
        //public string DisplayServiceName { get; set; }
        //public string ItRequestId { get; set; }
        //public bool? IsRequestAgain { get; set; }
        //public bool IsCompleted { get; set; }
        //public StatusDto Status { get; set; }
        //public int DaysRequested { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
