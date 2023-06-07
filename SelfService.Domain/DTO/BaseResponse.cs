namespace SelfService.Domain.DTO
{
    public interface IBaseResponse
    {
        public Response Header { get; set; }
    }
    public class Response
    {
        public string RequestId { get; set; }
        public Status Status { get; set; }
    }
    public class Status
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }

}