using SelfService.Entities.Consts;
using SelfService.Entities.Enum;
using ServiceStack.DataAnnotations;
using StackExchange.Redis;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class SavingDeductionAction : Entity
    {
        public Guid SavingDeductionId { get; set; }
        public virtual SavingDeduction SavingDeduction { get; set; }
        public DateTime? SubmitionDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public Guid RequestId { get; set; }
        public virtual Request Request { get; set; }
        [StringLength(maximumLength: Constants.NameLength)]
        public string RequestOrder { get; set; }
        public SavingDeductionRequestType RequestType { get; set; }
        public DateTime? EffectiveDate { get; set; }
        [StringLength(maximumLength: Constants.MaxLength20Validation)]
        public string RatioPercentage { get; set; }
        public SavingDeductionActionStatus RequestStatus { get; set; }
        public string WithdrawReason { get; set; }
        public DateTime? WithdrawTerminationDate { get; set; }
        public DateTime? WithdrawDeductionEndDate { get; set; }
        public DateTime? TemporaryStopDate { get; set; }
        public DateTime? TemporaryStopdeductionEndDate { get; set; }
        public int? TemporaryStopMonthsNumber { get; set; }
        public DateTime? TempStopEndFirstReminder { get; set; }
        public DateTime? TempStopEndSecondReminder { get; set; }

        public string Reason { get; set; }
    }
}
