namespace SelfService.Domain.DTO.Configuration
{
    public class SelfServiceConfiguration : ISelfServiceConfiguration
    {
        public string BpmServiceBaseUrl { get; set; }
        public string BpmInitiateRequestUrl { get; set; }
        public string BpmCompleteTaskUrl { get; set; }
        public string BpmGetTasksUrl { get; set; }
    }
}