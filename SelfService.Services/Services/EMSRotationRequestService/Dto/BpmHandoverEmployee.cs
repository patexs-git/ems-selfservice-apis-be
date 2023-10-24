
using Newtonsoft.Json;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    internal class BpmHandoverEmployee
    {
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
        [JsonProperty("futureManagerId")]
        public string FutureManagerId { get; set; }
        [JsonProperty("futureManager")]
        public BpmHandoverManager? FutureManager { get; set; }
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
        public BpmHandoverManager? futureManager { get; set; }
    }
}
