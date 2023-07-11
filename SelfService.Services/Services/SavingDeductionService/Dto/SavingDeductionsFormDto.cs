using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.SavingDeductionService.Dto
{
    public class ComboControl
    {
        public string key { get; set; }
        public string text { get; set; }
    }

    public class SavingDeductionsFormDto
    {
        public Guid SavingDeductionId { get; set; }
        public string userId { get; set; }
        public string employeeName { get; set; }
        public string department { get; set; }
        public string JobTitle { get; set; }
        public ComboControl RequestType { get; set; }
        public bool acknowledge { get; set; }
        public string EffectiveDate { get; set; }
        public ComboControl RatioPercentage { get; set; }
        public ComboControl InvestType { get; set; }
        public string ProgramJoiningDate { get; set; }
        public ComboControl ReasonOfWithdraw { get; set; }
        public Guid? RequestId { get; set; }
        public string RequestOrder { get; set; }
        public string WithdrawDeductionEndDate { get; set; }
        public string WithdrawTerminationDate { get; set; }
        public ComboControl TempStopMonthsNumber { get; set; }
        public string DeductionEndDate { get; set; }
        public string TempStopDate { get; set; }

    }
}
