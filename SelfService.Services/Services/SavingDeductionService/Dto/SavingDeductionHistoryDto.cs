using System;

namespace SelfService.Services.Services.SavingDeductionService.Dto
{
    public class SavingDeductionHistoryDto
    {
        public string RequestOrder { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string RatioPercentage { get; set; }
        public DateTime ProgramJoiningDate { get; set; }
        public string InvestType { get; set; }
        public int RequestStatus { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? TemporaryStopDate { get; set; }
        public DateTime? TempStopDeductionEndDate { get; set; }
        public int? TemporaryStopMonthsNumber { get; set; }
    }
}
