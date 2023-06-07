using SelfService.Integration.Dto;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.GetTasksByRequest
{
    public class GetTasksByRequestResponse : BpmCommonResponse
    {
        public string TotalTasksCount { get; set; }
    }
}
