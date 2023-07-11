using AutoMapper;
using com.pcbsys.nirvana.nAdmin;
using Microsoft.EntityFrameworkCore;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Consts;
using SelfService.Entities.Entities;
using SelfService.Entities.Enum;
using SelfService.Services.Services.SavingDeductionActionsService.Dto;
using SelfService.Services.Services.SavingDeductionService.Dto;
using System;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Youxel.EntityFramework;

namespace SelfService.Services.Services.SavingDeductionActionsService
{
    public class SavingDeductionActionService : ISavingDeductionActionService
    {
        private readonly ISavingDeductionActionsRepository _savingDeductionActionsRepository;
        private readonly IUnitOfWork _uow;
        private readonly ISavingDeductionRepository _savingDeductionRepository;
        public SavingDeductionActionService(IUnitOfWork uow, IIRequestRepository requestRepository)
        {
            _uow = uow;
            _savingDeductionActionsRepository = _uow.GetRepository<ISavingDeductionActionsRepository>();
            _savingDeductionRepository = _uow.GetRepository<ISavingDeductionRepository>();
        }

        public async Task<SavingDeductionAction> AddSavingDeductionActionAsync(SavingDeductionsFormDto savingDeductionsFormDto)
        {
            if (savingDeductionsFormDto == null)
                return null;
            var masterRequest = await _savingDeductionRepository
                .Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == savingDeductionsFormDto.SavingDeductionId && x.MasterRequestStatus == MasterRequestStatus.Active || x.MasterRequestStatus == MasterRequestStatus.TemporaryStop);
            if (masterRequest == null)
                return null;
            SavingDeductionRequestType requestType = Enum.Parse<SavingDeductionRequestType>(savingDeductionsFormDto.RequestType.key);
            SavingDeductionAction savingDeductionAction = new SavingDeductionAction();
            savingDeductionAction.RequestType = requestType;
            savingDeductionAction.SavingDeductionId = savingDeductionsFormDto.SavingDeductionId;
            savingDeductionAction.RequestId = savingDeductionsFormDto.RequestId.Value;
            savingDeductionAction.RequestOrder = savingDeductionsFormDto.RequestOrder;
            savingDeductionAction.RequestStatus = SavingDeductionActionStatus.Pending;
            savingDeductionAction.SubmitionDate = DateTime.Now;

            switch (requestType)
            {
                case SavingDeductionRequestType.UpdateTheRationPercentage:
                    savingDeductionAction.EffectiveDate = DateTime.ParseExact(savingDeductionsFormDto.EffectiveDate, Constants.DateFormat, null);
                    if (savingDeductionAction.EffectiveDate < masterRequest.EffectiveDate)
                        throw new Exception("Invalid Effective Date");

                    savingDeductionAction.RatioPercentage = savingDeductionsFormDto.RatioPercentage.text;
                    break;

                case SavingDeductionRequestType.TemporaryStop:
                    savingDeductionAction.EffectiveDate = masterRequest.LastEffectiveDate.Value;
                    savingDeductionAction.TemporaryStopDate = DateTime.ParseExact(savingDeductionsFormDto.TempStopDate, Constants.DateFormat, null);
                    savingDeductionAction.TemporaryStopMonthsNumber = int.Parse(savingDeductionsFormDto.TempStopMonthsNumber.text);
                    if (savingDeductionAction.TemporaryStopDate <= savingDeductionAction.EffectiveDate)
                        throw new Exception("Temporary stop date can't be before or equal to effective date");

                    var endDate = savingDeductionAction.TemporaryStopDate.Value.AddMonths(savingDeductionAction.TemporaryStopMonthsNumber.Value);

                    savingDeductionAction.TemporaryStopdeductionEndDate = new DateTime(endDate.Year, endDate.Month, 1);
                    break;

                case SavingDeductionRequestType.Withdraw:
                    savingDeductionAction.WithdrawReason = savingDeductionsFormDto.ReasonOfWithdraw.text;
                    savingDeductionAction.WithdrawTerminationDate = DateTime.ParseExact(savingDeductionsFormDto.WithdrawTerminationDate, Constants.DateFormat, null);
                    savingDeductionAction.WithdrawDeductionEndDate = savingDeductionAction.WithdrawTerminationDate;
                    switch (masterRequest.MasterRequestStatus)
                    {
                        case MasterRequestStatus.TemporaryStop:
                            if (savingDeductionAction.WithdrawTerminationDate < masterRequest.TemporaryStopDate || savingDeductionAction.WithdrawTerminationDate > masterRequest.TemporaryStopdeductionEndDate)
                            {
                                throw new Exception("Invalid Withdraw Termination Date");
                            }
                            break;
                        default:
                            if(savingDeductionAction.WithdrawTerminationDate < masterRequest.EffectiveDate)
                                throw new Exception("Invalid Withdraw Termination Date");
                            break;
                    }

                    break;

                case SavingDeductionRequestType.ContinueTheProgram:
                    savingDeductionAction.EffectiveDate = DateTime.ParseExact(savingDeductionsFormDto.EffectiveDate, Constants.DateFormat, null);
                    if(savingDeductionAction.EffectiveDate<masterRequest.EffectiveDate)
                        throw new Exception("Invalid Effective Date");

                    break;
                default:
                    break;
            }

            await _savingDeductionActionsRepository.AddAsync(savingDeductionAction);
            return savingDeductionAction;
        }
    }
}
