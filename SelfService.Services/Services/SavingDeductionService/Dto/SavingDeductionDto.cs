using SelfService.Entities.Consts;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SelfService.Services.Services.SavingDeductionService.Dto
{
    public class SavingDeductionDto
    {
        public SavingDeductionDto()
        {
            SavingDeductionSubmitionStatus= new SavingDeductionSubmitionStatusDto();
        }
        public Guid Id { get; set; }
        public DateTime SubmitionDate { get; set; }
        public DateTime CompletionDate { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeDepartment { get; set; }
        public string EmployeeJobTitle { get; set; }
        public Guid RequestId { get; set; }
        public int? MasterRequestStatus { get; set; }
        public DateTime? LastEffectiveDate { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string RatioPercentage { get; set; }
        public string LastRatioPercentage { get; set; }
        public string InvestType { get; set; }
        public string InvestTypeId { get; set; }
        public int RequestStatus { get; set; }
        public string WithdrawReason { get; set; }
        public DateTime? WithdrawTerminationDate { get; set; }
        public DateTime? WithdrawDeductionEndDate { get; set; }
        public DateTime? TemporaryStopDate { get; set; }
        public DateTime? TemporaryStopdeductionDate { get; set; }
        public DateTime? TemporaryStopdeductionEndDate { get; set; }
        public int? TemporaryStopMonthsNumber { get; set; }
        public Guid? LastActionRequestId { get; set; }
        public DateTime LastActionUpdateDate { get; set; }
        public string LastApprovedActionRequestOrder { get; set; }
        public SavingDeductionSubmitionStatusDto SavingDeductionSubmitionStatus { get; set; }
        public DateTime? WithDrawFreezingOnDate { get; set; }
        public DateTime? TempStopFreezingOnDate { get; set; }
        public DateTime? TempStopFreezingEndDate { get; set; }
        public DateTime? ContinueFreezingOnDate { get; set; }
        public DateTime? UpdateRatioFreezingOnDate { get; set; }
        public DateTime? LockedUntilDate { get; set; }
        public string PendingRequestOrder { get; set; }

    }
}
