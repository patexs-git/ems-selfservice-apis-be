namespace SelfService.Domain.DTO.ApproverRequestAllowance
{
    public class AddApproverRequestAllowanceDTO
    {
        public string RequestId { get; set; }
        public string BpmtaskId { get; set; }
        public string[] UserIds { get; set; }
    }
}
