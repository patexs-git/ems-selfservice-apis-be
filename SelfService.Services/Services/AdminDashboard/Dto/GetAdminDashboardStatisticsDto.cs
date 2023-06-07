using Newtonsoft.Json;

namespace SelfService.Services.Services.AdminDashboard.Dto
{
    public class GetAdminDashboardStatisticsDto
    {
        [JsonProperty("allReqs")]
        public int AllRequests { get; set; }
        [JsonProperty("socReq")]
        public int SocialRequests { get; set; }
        [JsonProperty("medLoReq")]
        public int MedicalLowRiskRequests { get; set; }
        [JsonProperty("medHiReq")]
        public int MedicalHighRiskRequests { get; set; }
    }
}
