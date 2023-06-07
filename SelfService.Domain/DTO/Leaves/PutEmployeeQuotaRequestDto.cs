namespace SelfService.Domain.Dto.Leaves
{
    public class PutEmployeeQuotaRequestDto
    {
        public Quota oldQuota { get; set; }
        public Quota newQuota { get; set; }
    }
    public class Quota
    {
        public string startDate { get; set; }
        public string endDate { get; set; }
        public string balance { get; set; }
    }
}