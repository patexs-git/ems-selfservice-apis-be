using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Responses
{
    public class EmployeeVacationInfoResponse
    {
        [JsonProperty("vacationDetails")]
        public EmployeeVacationInfo EmployeeVacationInfo { get; set; }
    }

    public class EmployeeVacationInfo
    {
        [JsonProperty("activeVacation")]
        public bool ActiveVacation { get; set; }
        [JsonProperty("employeeID")]
        public string EmployeeId { get; set; }
        [JsonProperty("tillDate")]
        public string TillDate { get; set; }
    }
}
