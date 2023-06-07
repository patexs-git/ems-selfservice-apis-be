using SelfService.Domain.DTO;

namespace SelfService.Services.Services.TasksService.Dto
{
  public  class ResendRequestDto
    {
        public InitiateRequestDtoRoot InitiateRequestDto { get; set; }
        public ExecuteActionDto ExecuteAction { get; set; }
    }
}
