using SelfService.Entities.Entities;
using SelfService.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.SavingDeductionActionsService.Dto
{
    public class SavingDeductionActionDto
    {
        public Guid SavingDeductionId { get; set; }
        public DateTime SubmitionDate { get; set; }
        public DateTime CompletionDate { get; set; }
        public Guid RequestId { get; set; }
        public SavingDeductionRequestType RequestType { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int RatioPercentage { get; set; }
        public StatusParent RequestStatus { get; set; }
        public string WithdrawReason { get; set; }
        public DateTime? WithdrawTerminationDate { get; set; }
        public DateTime? WithdrawDeductionEndDate { get; set; }
        public DateTime? TemporaryStopDate { get; set; }
        public DateTime? TemporaryStopdeductionDate { get; set; }
        public DateTime? TemporaryStopdeductionEndDate { get; set; }
        public int? TemporaryStopMonthsNumber { get; set; }
    }
}
