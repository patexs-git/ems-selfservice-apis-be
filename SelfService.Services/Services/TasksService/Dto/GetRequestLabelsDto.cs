namespace SelfService.Services.Services.TasksService.Dto
{
    public class GetRequestLabelsDto
    {
        // number of requests which assigned to the logged in user.
        public int MyRequests { get; set; }

        // number of requests which are not assigned to any.
        public int NewRequests { get; set; }

        // number of requests which are not completed.
        public int OpenRequests { get; set; }
    }
}
