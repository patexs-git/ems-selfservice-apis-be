using Newtonsoft.Json;

namespace SelfService.Integration.Repositories.EMSRepository.Dtos.Body
{
    public class AddEmployeeMovementBody
    {
        [JsonProperty("employeeMovement")]
        public AddEmployeeMovementDto AddEmployeeMovementDto { get; set; }
    }
    public class AddEmployeeMovementDto
    {
        [JsonProperty("effectiveDate")]
        public string EffectiveDate { get; set; }
        [JsonProperty("employeeID")]
        public string EmployeeId { get; set; }
        [JsonProperty("joiningDate")]
        public string JoiningDate { get; set; }
        [JsonProperty("positionID")]
        public string PositionId { get; set; }
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
    }
}
