
using Newtonsoft.Json;
using SelfService.Services.InternalServices.CompensationInternalService.Dto;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    internal class BpmHandoverEmployee
    {
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        [JsonProperty("futureManagerId")]
        public string FutureManagerId { get; set; }
        [JsonProperty("futureManager")]
        public BpmHandoverManager FutureManager { get; set; }
        public AutoFutureEmployeeCompensationDto FutureCompensation { get; set; }
        public string JobId { get; set; }
        public string CurrentPositionId { get; set; }
        public string FuturePositionId { get; set; }
        public InfoDetails Sector { get; set; }
        public InfoDetails CurrentLocation { get; set; }
        public InfoDetails FutureLocation { get; set; }
    }

    internal class BpmHandoverManager
    {
        [JsonProperty("Id")]
        public string Id { get; set; }
        [JsonProperty("Name")]
        public string ManagerName { get; set; }
        [JsonProperty("emailAddress")]
        public string Email { get; set; }
    }

    internal class BPMHandoverGen
    {
        [JsonProperty("parentRequestId")]
        public string parentRequestId { get; set; }
        [JsonProperty("futureManager")]
        public BpmHandoverManager FutureManager { get; set; }
    }

    internal class InfoDetails
    {
        public string Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }

        public InfoDetails(string id, string nameEn, string nameAr)
        {
            this.Id = id;
            this.NameEn = nameEn;
            this.NameAr = nameAr;
            
        }
    }

}
