
using Newtonsoft.Json;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    internal class BpmHandoverEmployee
    {
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
        [JsonProperty("futureManagerId")]
        public string FutureManagerId { get; set; }
    }
}
