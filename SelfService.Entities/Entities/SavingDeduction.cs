using SelfService.Entities.Consts;
using SelfService.Entities.Enum;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Youxel.Entities;

namespace SelfService.Entities.Entities
{
    public class SavingDeduction : Entity
    {
        public DateTime? SubmitionDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        [StringLength(maximumLength: Constants.FKMaxLength)]
        public string EmployeeId { get; set; }
        [StringLength(maximumLength: Constants.NameLength)]
        public string EmployeeName { get; set; }
        [StringLength(maximumLength: Constants.NameLength)]
        public string EmployeeDepartment { get; set; }
        [StringLength(maximumLength: Constants.NameLength)]
        public string EmployeeJobTitle { get; set; }
        public Guid RequestId { get; set; }
        public virtual Request Request { get; set; }
        [StringLength(maximumLength: Constants.NameLength)]
        public string RequestOrder { get; set; }
        public MasterRequestStatus? MasterRequestStatus { get; set; }
        public DateTime? LastEffectiveDate { get; set; }
        public DateTime EffectiveDate { get; set; }
        [StringLength(maximumLength: Constants.MaxLength20Validation)]
        public string RatioPercentage { get; set; }
        [StringLength(maximumLength: Constants.MaxLength20Validation)]
        public string LastRatioPercentage { get; set; }
        [StringLength(maximumLength: Constants.NameLength)]
        public string InvestType { get; set; }
        public int InvestTypeId { get; set; }
        public StatusParent RequestStatus { get; set; }
        public string WithdrawReason { get; set; }
        public DateTime? WithdrawTerminationDate { get; set; }
        public DateTime? WithdrawDeductionEndDate { get; set; }
        public DateTime? TemporaryStopDate { get; set; }
        public DateTime? TemporaryStopdeductionEndDate { get; set; }
        public int? TemporaryStopMonthsNumber { get; set; }
        public Guid? LastActionRequestId { get; set; }
        public virtual Request LastActionRequest { get; set; }
        public DateTime? LastActionUpdateDate { get; set; }
        public virtual ICollection<SavingDeductionAction> SavingDeductionActions { get; set; }
    }
}
