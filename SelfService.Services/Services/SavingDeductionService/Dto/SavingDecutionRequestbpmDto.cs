namespace SelfService.Services.Services.SavingDeductionService.Dto
{
    public class InvestDetails
    {
        public string key { get; set; }
        public string type { get; set; }
    }

    public class RequestDetails
    {
        public string key { get; set; }
        public string type { get; set; }
        public string status { get; set; }
        public string number { get; set; }
        public string date { get; set; }
    }

    

    public class SavingsDeductionsData
    {
        public RequestDetails requestDetails { get; set; }
        public string effectiveDate { get; set; }
        public string ratioInPercentage { get; set; }
        public InvestDetails investDetails { get; set; }
        public string programJoiningDate { get; set; }
        public TemporaryData temporaryData { get; set; }
        public ReasonOfWithDraw reasonOfWithdraw { get; set; }
        public string terminationDate { get; set; }
        public string deductionEndDate { get; set; }
    }
    public class ReasonOfWithDraw
    {
        public string key { get; set; }
        public string type { get; set; }
    }
    public class SavingDecutionRequestbpmDto
    {
        public SavingsDeductionsData savingsDeductionsData { get; set; }
    }

    public class TemporaryData
    {
        public string stopMonthsNumber { get; set; }
        public string stopDate { get; set; }
        public string stopDeductionEndDate { get; set; }
    }

}
