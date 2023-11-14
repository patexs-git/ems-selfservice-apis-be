using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using MoreLinq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DTO;
using SelfService.Entities.Consts;
using SelfService.Entities.Entities;
using SelfService.Entities.Enum;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.BpmRepository.Dtos.InitiateRequest;
using SelfService.Integration.Repositories.HousingRepository;
using SelfService.Integration.Repositories.NotificationRepository;
using SelfService.Integration.Repositories.SavingDeductionLookupRepository;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Common.Dtos;
using SelfService.Services.Profiler.MappingProfiles;
using SelfService.Services.Services.RequestServices;
using SelfService.Services.Services.SavingDeductionService.Dto;
using SelfService.Services.Services.TrainingBudgetService.Dto;
using SelfService.Services.Services.UserServices;
using ServiceStack;
using Youxel.BaseServices.Models;
using Youxel.Dtos;
using Youxel.Dtos.UserManager.ProfileDto;
using Youxel.EntityFramework;
using static SelfService.Integration.Repositories.SavingDeductionLookupRepository.SavingDeductionLookupRepository;

namespace SelfService.Services.Services.SavingDeductionService
{
    public class SavingDeductionService : ISavingDeductionService
    {
        private readonly IIRequestRepository _requestRepository;
        private readonly ISavingDeductionRepository _savingDeductionRepository;
        private readonly ISavingDeductionActionsRepository _savingDeductionActionsRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IUserCacheService _userCacheService;
        private readonly IServiceRepository _serviceRepository;

        private static SavingDeductionRequestType[] freezingTypes =
                       { SavingDeductionRequestType.Withdraw, SavingDeductionRequestType.TemporaryStop,SavingDeductionRequestType.ContinueTheProgram,SavingDeductionRequestType.UpdateTheRationPercentage};
        private readonly IBpmRepository _bpmRepository;
        private readonly ISavingDeductionLookupRepository _lookupRepository;


        private readonly IEmployeeEvaluationRepository _employeeEvaluationRepository;
        private readonly IHousingRepository _HousingIntegrationRepository;

        public SavingDeductionService(IMapper mapper, ISavingDeductionRepository savingDeductionRepository, IIRequestRepository requestRepository, IUnitOfWork uow,
            IBpmRepository bpmRepository, IUserCacheService userCacheService, ISavingDeductionLookupRepository lookupRepository, IHousingRepository HousingIntegrationRepository)
        {
            _uow = uow;
            _savingDeductionRepository = _uow.GetRepository<ISavingDeductionRepository>();
            _savingDeductionActionsRepository = _uow.GetRepository<ISavingDeductionActionsRepository>();
            _employeeEvaluationRepository = _uow.GetRepository<IEmployeeEvaluationRepository>();
            _serviceRepository = _uow.GetRepository<IServiceRepository>();
            _mapper = mapper;
            _savingDeductionRepository = savingDeductionRepository;
            _requestRepository = requestRepository;
            _bpmRepository = bpmRepository;
            _userCacheService = userCacheService;
            _lookupRepository = lookupRepository;
            _HousingIntegrationRepository = HousingIntegrationRepository;
        }

        public async Task<SavingDeductionResponseDto> AddSavingDeductionAsync(SavingDeductionsFormDto savingDeductionFormDto, EmployeeInfoDto employee)
        {
            var requestType = Enum.Parse<SavingDeductionRequestType>(savingDeductionFormDto.RequestType.key);
            switch (requestType)
            {
                case SavingDeductionRequestType.New:
                    var savingDeduction = _mapper.Map<SavingDeduction>(savingDeductionFormDto);
                    savingDeduction.SubmitionDate = DateTime.Now;
                    savingDeduction.RequestStatus = Entities.Enum.StatusParent.Pending;
                    savingDeduction.MasterRequestStatus = null;
                    savingDeduction.EmployeeDepartment = employee.DepartmentName;
                    savingDeduction.EmployeeId = employee.ERPEmployeeId;
                    savingDeduction.EmployeeJobTitle = employee.JobTitle;
                    savingDeduction.EmployeeName = employee.Name;
                    savingDeduction.RequestId = savingDeductionFormDto.RequestId.Value;
                    savingDeduction.RequestOrder = savingDeductionFormDto.RequestOrder;
                    savingDeduction.LastRatioPercentage = savingDeduction.RatioPercentage;
                    savingDeduction.LastEffectiveDate = savingDeduction.EffectiveDate;

                    await _savingDeductionRepository.AddAsync(savingDeduction);
                    return new SavingDeductionResponseDto
                    {
                        Result = _uow.Commit() > 0,
                        SavingDeductionDto = _mapper.Map<SavingDeductionDto>(savingDeduction),
                        SavingDeduction = savingDeduction
                    };
                default:
                    break;
            }
            return new SavingDeductionResponseDto
            {
                Result = false
            };
        }
        public async Task<bool> CanSavingDeductionAsync(string employeeId, SavingDeductionRequestType requestType, string WithdrawTerminationDate = null)
        {
            if (await HasPendingSavingsAsync(employeeId))
                return false;
            if (await IsFreezedAsync(employeeId, freezingTypes))
                return false;

            switch (requestType)
            {
                case SavingDeductionRequestType.New:
                    if (!await CanSubmitNewAsync(employeeId))
                        return false;

                    if (await IsLowRatingAsync(employeeId))
                        return false;
                    break;

                case SavingDeductionRequestType.UpdateTheRationPercentage:
                case SavingDeductionRequestType.TemporaryStop:
                    return (await CanTempStopOrUpdatRatioAsync(employeeId, requestType)).CanSubmit;

                case SavingDeductionRequestType.Withdraw:
                    if (!await _savingDeductionRepository
                        .Any(x => (x.MasterRequestStatus == MasterRequestStatus.Active || x.MasterRequestStatus == MasterRequestStatus.TemporaryStop) && x.EmployeeId == employeeId))
                        return false;

                    DateTime.TryParseExact(WithdrawTerminationDate, Constants.DateFormat, null, System.Globalization.DateTimeStyles.None, out DateTime terminationDate);
                    if (await _savingDeductionRepository
                        .Any(x => x.MasterRequestStatus == MasterRequestStatus.Active && x.EffectiveDate > terminationDate && x.EmployeeId == employeeId))
                        return false;

                    var action = await _savingDeductionRepository
                                                .Query().AsNoTracking()
                                                .Where(x => x.MasterRequestStatus == MasterRequestStatus.TemporaryStop && x.EmployeeId == employeeId)
                                                        .Include(x => x.SavingDeductionActions)
                                                //.Where(x => x.RequestType == SavingDeductionRequestType.TemporaryStop).OrderByDescending(x => x.SubmitionDate))
                                                .FirstOrDefaultAsync();
                    if (action != null)
                    {
                        if (action.SavingDeductionActions.Any())
                        {

                            if (terminationDate > action.SavingDeductionActions.OrderByDescending(x => x.CompletionDate).FirstOrDefault(x => x.RequestType == SavingDeductionRequestType.TemporaryStop && x.RequestStatus == SavingDeductionActionStatus.Approved)?.TemporaryStopdeductionEndDate)
                                return false;
                        }
                    }

                    break;
                case SavingDeductionRequestType.ContinueTheProgram:
                    if (!await _savingDeductionRepository
                       .Any(x => (x.MasterRequestStatus == MasterRequestStatus.TemporaryStop) && x.EmployeeId == employeeId))
                        return false;
                    break;
                default:
                    break;
            }


            return true;
        }

        private async Task<bool> CanSubmitNewAsync(string employeeId)
        {
            if (await _savingDeductionRepository
                            .Any(x => x.RequestStatus == Entities.Enum.StatusParent.Pending && x.EmployeeId == employeeId))
            {
                LogWriter.LogWrite("New - Already Has Pending Request", "CanSavingDeductionAsync", "employeeId:" + employeeId);
                return false;
            }

            if (await _savingDeductionRepository
                .Any(x => (x.MasterRequestStatus == MasterRequestStatus.TemporaryStop || x.MasterRequestStatus == MasterRequestStatus.Active) && x.EmployeeId == employeeId))
            {
                LogWriter.LogWrite("New - Already Has TempStop Or Active Request", "CanSavingDeductionAsync", "employeeId:" + employeeId);
                return false;
            }
            if (await IsLockedAsync(employeeId))
                return false;

            return true;
        }

        private async Task<bool> IsLowRatingAsync(string employeeId)
        {
            var result = await _HousingIntegrationRepository.GetEmployeePerformanceEvaluationInformation(employeeId);
            if(result?.Data != null)
            {
                var rating = result.Data.OrderByDescending(x => x.endDate).FirstOrDefault().rating;
                if (rating != null)
                {
                    return double.TryParse(rating, out double value) && value < 3;
                }
                return true;
            }
            return true;
        }

        private async Task<bool> IsLockedAsync(string employeeId)
        {
            return await _savingDeductionRepository
                                    .Any(x => x.MasterRequestStatus == MasterRequestStatus.Withdraw && x.WithdrawDeductionEndDate > DateTime.Now.AddMonths(-3) && x.EmployeeId == employeeId);
        }

        private async Task<bool> IsFreezedAsync(string employeeId, params SavingDeductionRequestType[] requestTypes)
        {
            if (requestTypes.Length != 0)
            {
                foreach (var requestType in requestTypes)
                {
                    if (requestType == SavingDeductionRequestType.Withdraw)
                    {
                        if (await _savingDeductionRepository.Query().Include(x => x.SavingDeductionActions)
                                        .AnyAsync(x => (x.MasterRequestStatus == MasterRequestStatus.Active || x.MasterRequestStatus == MasterRequestStatus.TemporaryStop)
                                                    && x.SavingDeductionActions != null
                                                    && x.SavingDeductionActions.OrderByDescending(s => s.CompletionDate).FirstOrDefault(s => s.RequestStatus == SavingDeductionActionStatus.Approved).RequestType == requestType && x.EmployeeId == employeeId))

                            return true;
                    }
                    else if (requestType == SavingDeductionRequestType.ContinueTheProgram || requestType == SavingDeductionRequestType.UpdateTheRationPercentage)
                    {
                        if (await _savingDeductionRepository.Query().Include(x => x.SavingDeductionActions)
                                        .AnyAsync(x => (x.MasterRequestStatus == MasterRequestStatus.Active || x.MasterRequestStatus == MasterRequestStatus.TemporaryStop)
                                                    && x.SavingDeductionActions != null
                                                     && x.SavingDeductionActions.OrderByDescending(s => s.CompletionDate).FirstOrDefault(s => s.RequestStatus == SavingDeductionActionStatus.Approved).RequestType == requestType
                                                     && x.SavingDeductionActions.OrderByDescending(s => s.CompletionDate).FirstOrDefault(s => s.RequestStatus == SavingDeductionActionStatus.Approved).EffectiveDate != x.LastEffectiveDate
                                                     && x.EmployeeId == employeeId))

                            return true;
                    }
                    else
                    {
                        if (await _savingDeductionRepository.Query().Include(x => x.SavingDeductionActions)
                                        .AnyAsync(x => (x.MasterRequestStatus == MasterRequestStatus.Active)
                                                    && x.SavingDeductionActions != null
                                                     && x.SavingDeductionActions.OrderByDescending(s => s.CompletionDate).FirstOrDefault(s => s.RequestStatus == SavingDeductionActionStatus.Approved).RequestType == requestType && x.EmployeeId == employeeId))

                            return true;
                    }

                }

            }
            return false;
        }

        private async Task<(bool CanSubmit, UpdateRatioTempStopSubmitStatus status)> CanTempStopOrUpdatRatioAsync(string employeeId, SavingDeductionRequestType requestType)
        {

            if (await IsFreezedAsync(employeeId, freezingTypes))
            {
                return (false, UpdateRatioTempStopSubmitStatus.Freezed);
            }
            var savingDeduction = await _savingDeductionRepository.Query().AsNoTracking()
                                                    .FirstOrDefaultAsync(x => x.MasterRequestStatus == MasterRequestStatus.Active && x.EmployeeId == employeeId);
            if (savingDeduction != null)
            {
                var savingdeductionActions = await _savingDeductionActionsRepository.Query().AsNoTracking()
                                           .Where(x => x.RequestStatus == SavingDeductionActionStatus.Approved && x.RequestType == requestType && x.SavingDeductionId == savingDeduction.Id)
                                           .ToListAsync();

                if (!savingdeductionActions.Any())
                {
                    if (savingDeduction.EffectiveDate.AddYears(1) > DateTime.Now)
                        return (false, UpdateRatioTempStopSubmitStatus.FirstYearLock);
                }
                else
                {
                    if (DateTime.Now < savingdeductionActions.Select(x => x.SubmitionDate).OrderByDescending(x => x).FirstOrDefault()?.AddYears(1))
                        return (false, UpdateRatioTempStopSubmitStatus.ExistRequestInYearLock);
                }
            }
            else
                return (false, UpdateRatioTempStopSubmitStatus.NoActiveRequst);

            return (true, UpdateRatioTempStopSubmitStatus.CanSubmit);
        }

        private async Task<bool> HasPendingSavingsAsync(string employeeId)
        {
            return await _savingDeductionRepository.Query().Include(x => x.SavingDeductionActions)
                .AnyAsync(x => (x.RequestStatus == Entities.Enum.StatusParent.Pending || (x.SavingDeductionActions.Any() && x.SavingDeductionActions.Any(x => x.RequestStatus == SavingDeductionActionStatus.Pending))) && x.EmployeeId == employeeId);
        }

        public SavingDeductionsFormDto PrepareSavingDeductionDto(InitiateRequestDto[] payload)
        {
            var data = (payload[1].value[0]).ToString();

            return JsonConvert.DeserializeObject<SavingDeductionsFormDto>(data);
        }
        public async Task<bool> IsValidLookups(SavingDeductionsFormDto savingDeductionFormDto, Language lang)
        {

            bool isArabic = lang == Language.Ar;

            var requestTypes = await _lookupRepository.GetSavingBankRequestType(isArabic);
            var types = requestTypes.Result.Data as List<MyData>;
            if (!types.Any(x => x.Label == savingDeductionFormDto.RequestType.text && x.Id == savingDeductionFormDto.RequestType.key))
            {
                LogWriter.LogWrite("Request Type", "ValidateLookups", JsonConvert.SerializeObject(savingDeductionFormDto));
                throw new ArgumentException("Request Type");
            }

            var requestType = Enum.Parse<SavingDeductionRequestType>(savingDeductionFormDto.RequestType.key);

            if (requestType == SavingDeductionRequestType.New || requestType == SavingDeductionRequestType.UpdateTheRationPercentage)
            {
                var ratioPercentages = await _lookupRepository.GetSavingBankRatioPercentage(isArabic);
                var data = ratioPercentages.Result.Data as List<MyData>;
                if (!data.Any(x => x.Label == savingDeductionFormDto.RatioPercentage.text && x.Id == savingDeductionFormDto.RatioPercentage.key))
                {
                    LogWriter.LogWrite("Invalid ratio percenatge", "ValidateLookups", JsonConvert.SerializeObject(savingDeductionFormDto));
                    throw new ArgumentException("Invalid ratio");
                }
            }
            if (requestType == SavingDeductionRequestType.New)
            {
                var investTypes = await _lookupRepository.GetSavingBankInvestment(isArabic);
                var data = investTypes.Result.Data as List<MyData>;
                if (!data.Any(x => x.Label == savingDeductionFormDto.InvestType.text && x.Id == savingDeductionFormDto.InvestType.key))
                {
                    LogWriter.LogWrite("Invalid Invest Type", "ValidateLookups", JsonConvert.SerializeObject(savingDeductionFormDto));
                    throw new ArgumentException("Invest Type");
                }
            }

            if (requestType == SavingDeductionRequestType.Withdraw)
            {
                var withdrawReasons = await _lookupRepository.GetSavingBankReasonForWithdraw(isArabic);
                var data = withdrawReasons.Result.Data as List<MyData>;
                if (!data.Any(x => x.Label == savingDeductionFormDto.ReasonOfWithdraw.text || x.Id == savingDeductionFormDto.ReasonOfWithdraw.key))
                {
                    LogWriter.LogWrite("Invalid ReasonOfWithdraw", "ValidateLookups", JsonConvert.SerializeObject(savingDeductionFormDto));
                    throw new ArgumentException("ReasonOfWithdraw");
                }
            }

            return true;
        }
        public SavingDecutionRequestbpmDto PrepareSavingDeductionBPMDto(SavingDeductionDto savingDeduction, SavingDeductionsFormDto savingDeductionFormDto)
        {
            var requestType = Enum.Parse<SavingDeductionRequestType>(savingDeductionFormDto.RequestType.key);
            SavingDecutionRequestbpmDto savingDecutionRequestbpmDto = new SavingDecutionRequestbpmDto()
            {
                savingsDeductionsData = new SavingsDeductionsData()
                {
                    requestDetails = new RequestDetails()
                    {
                        date = DateTime.Now.ToString(Constants.DateFormat),
                        number = savingDeductionFormDto.RequestOrder,
                        status = savingDeduction.MasterRequestStatus != null ? ((MasterRequestStatus)savingDeduction.MasterRequestStatus).ToString() : "Pending",
                        type = savingDeductionFormDto.RequestType.text,
                        key = savingDeductionFormDto.RequestType.key
                    }
                }
            };

            if (requestType == SavingDeductionRequestType.UpdateTheRationPercentage || requestType == SavingDeductionRequestType.ContinueTheProgram)
            {
                savingDecutionRequestbpmDto.savingsDeductionsData.effectiveDate = DateTime.ParseExact(savingDeductionFormDto.EffectiveDate, Constants.DateFormat, null).ToString(Constants.DateFormat); ;
            }
            else
            {
                savingDecutionRequestbpmDto.savingsDeductionsData.effectiveDate = savingDeduction.LastEffectiveDate?.ToString(Constants.DateFormat);
            }

            savingDecutionRequestbpmDto.savingsDeductionsData.investDetails = new InvestDetails()
            {
                type = savingDeduction?.InvestType,
                key = savingDeduction?.InvestTypeId,
            };
            savingDecutionRequestbpmDto.savingsDeductionsData.programJoiningDate = savingDeduction.EffectiveDate.ToString(Constants.DateFormat);
            savingDecutionRequestbpmDto.savingsDeductionsData.ratioInPercentage = requestType != SavingDeductionRequestType.UpdateTheRationPercentage ?
                                                                                                savingDeduction?.LastRatioPercentage != null ?
                                                                                                        savingDeduction?.LastRatioPercentage?.Replace("%", "")
                                                                                                   : savingDeduction?.RatioPercentage?.Replace("%", "")
                                                                                              : savingDeductionFormDto.RatioPercentage?.text.Replace("%", "");
            savingDecutionRequestbpmDto.savingsDeductionsData.temporaryData = new TemporaryData();
            if (requestType == SavingDeductionRequestType.TemporaryStop)
            {
                savingDecutionRequestbpmDto.savingsDeductionsData.temporaryData.stopDate = savingDeductionFormDto.TempStopDate;
                savingDecutionRequestbpmDto.savingsDeductionsData.temporaryData.stopMonthsNumber = savingDeductionFormDto?.TempStopMonthsNumber?.text;

                var endDate = DateTime
                            .ParseExact(savingDeductionFormDto.TempStopDate, Constants.DateFormat, null).
                            AddMonths(int.Parse(savingDeductionFormDto?.TempStopMonthsNumber?.text));

                savingDecutionRequestbpmDto.savingsDeductionsData.temporaryData.stopDeductionEndDate = new DateTime(endDate.Year, endDate.Month, 1).ToString(Constants.DateFormat);
            }



            savingDecutionRequestbpmDto.savingsDeductionsData.deductionEndDate = requestType == SavingDeductionRequestType.Withdraw ?
                                                                                                         savingDeduction?.LastEffectiveDate?.ToString(Constants.DateFormat) : null;
            savingDecutionRequestbpmDto.savingsDeductionsData.reasonOfWithdraw = new ReasonOfWithDraw()
            {
                key = savingDeductionFormDto.ReasonOfWithdraw?.key,
                type = savingDeductionFormDto.ReasonOfWithdraw?.text,
            };
            savingDecutionRequestbpmDto.savingsDeductionsData.terminationDate = !string.IsNullOrEmpty(savingDeductionFormDto.WithdrawTerminationDate) ? DateTime.ParseExact(savingDeductionFormDto.WithdrawTerminationDate, Constants.DateFormat, null).ToString(Constants.DateFormat) : null;
            return savingDecutionRequestbpmDto;
        }

        public async Task<bool> UpdateSavingDeductionDecision(UpdateSavingDeductionsDecision updateEmployeeReques)
        {
            try
            {

                LogWriter.LogWrite(JsonConvert.SerializeObject(updateEmployeeReques), "SavingDeductionsService UpdateSavingDeductionDecision payload", "RequestId:" + updateEmployeeReques.RequestOrder);

                SavingDeductionRequestType requestType = (SavingDeductionRequestType)int.Parse(updateEmployeeReques.RequestType);
                var savingDeductions = await GetSavingDeductionToHandleDesicionAsync(updateEmployeeReques.RequestOrder, requestType);

                SavingDeductionAction savingDeductionAction = null;

                if (requestType != SavingDeductionRequestType.New)
                {
                    if (!savingDeductions.SavingDeductionActions.Any(x => x.RequestStatus == SavingDeductionActionStatus.Pending))
                    {
                        return false;
                    }
                    savingDeductionAction = savingDeductions.SavingDeductionActions.FirstOrDefault(x => x.RequestStatus == SavingDeductionActionStatus.Pending);
                    savingDeductionAction.CompletionDate = DateTime.Now;

                }

                bool isApproved = string.Equals(updateEmployeeReques.Action, Constants.Approved, StringComparison.InvariantCultureIgnoreCase);
                bool isAutoReject = string.Equals(updateEmployeeReques.Action, Constants.AutoReject, StringComparison.InvariantCultureIgnoreCase);

                switch (requestType)
                {
                    case SavingDeductionRequestType.New:
                        if (isApproved)
                        {
                            savingDeductions.MasterRequestStatus = MasterRequestStatus.Active;
                            savingDeductions.RequestStatus = Entities.Enum.StatusParent.Approved;
                            savingDeductions.LastActionUpdateDate = DateTime.Now;
                            savingDeductions.LastActionRequestId = savingDeductions.RequestId;
                        }
                        else
                            savingDeductions.RequestStatus = Entities.Enum.StatusParent.Rejected;

                        savingDeductions.CompletionDate = DateTime.Now;
                        savingDeductions.LastActionUpdateDate = DateTime.Now;
                        break;

                    default:
                        break;
                }
                if (requestType != SavingDeductionRequestType.New)
                {
                    if (isApproved)
                        savingDeductionAction.RequestStatus = SavingDeductionActionStatus.Approved;
                    else if (isAutoReject)
                        savingDeductionAction.RequestStatus = SavingDeductionActionStatus.AutoRejected;
                    else
                        savingDeductionAction.RequestStatus = SavingDeductionActionStatus.Rejected;

                    savingDeductionAction.Reason = updateEmployeeReques.Reason;

                    await _savingDeductionActionsRepository.UpdateAsync(savingDeductionAction);
                }

                if (requestType != SavingDeductionRequestType.New && !freezingTypes.Contains(requestType) && isApproved)
                {
                    savingDeductions.LastActionUpdateDate = DateTime.Now;
                    savingDeductions.LastActionRequestId = savingDeductionAction.RequestId;
                }
                await _savingDeductionRepository.UpdateAsync(savingDeductions);
                return await _uow.CommitAsync() > 0;
            }
            catch (Exception ex)
            {
                LogWriter.LogWrite(ex.Message, "SavingDeductionsService UpdateSavingDeductionDecision", updateEmployeeReques.RequestOrder);
                throw;

            }
        }


        private async Task<SavingDeduction> GetSavingDeductionToHandleDesicionAsync(string requestOrder, SavingDeductionRequestType requestType)
        {
            var request = await _requestRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.RequestOrder == requestOrder);
            if (request == null)
            {
                throw new Exception("RequestOrder Not found");
            }
            SavingDeduction savingDeduction;
            if (requestType == SavingDeductionRequestType.New)
                savingDeduction = await _savingDeductionRepository.GetAsync(x => x.RequestId == request.Id && x.RequestStatus == Entities.Enum.StatusParent.Pending);
            else
                savingDeduction = (await _savingDeductionActionsRepository.Query().AsNoTracking().Include(x => x.SavingDeduction).FirstOrDefaultAsync(x => x.RequestId == request.Id && x.RequestStatus == SavingDeductionActionStatus.Pending))?.SavingDeduction;

            if (savingDeduction == null)
            {
                throw new Exception("savingDeductions Not found for provided request");
            }
            return savingDeduction;
        }

        /// <summary>
        /// Get Saving Deduction using employee id
        /// </summary>
        /// <param name="id">employee id</param>
        /// <returns></returns>
        public async Task<SavingDeductionDto> GetAsync(string employeeId)
        {
            var savingDeductionDto = new SavingDeductionDto();
            var savingDeduction = await _savingDeductionRepository
                                                      .Query().Include(x => x.Request)
                                                      .Include(x => x.SavingDeductionActions)
                                                      .ThenInclude(x => x.Request)
                                                      .Where(x => x.EmployeeId == employeeId && x.RequestStatus != Entities.Enum.StatusParent.Rejected)
                                                      .AsNoTracking()
                                                      .OrderByDescending(x => x.SubmitionDate)
                                                      .FirstOrDefaultAsync();
            if (savingDeduction != null)
            {

                savingDeductionDto = _mapper
                            .Map<SavingDeductionDto>(savingDeduction);
                savingDeductionDto.LastApprovedActionRequestOrder = savingDeduction.SavingDeductionActions.Any() ? savingDeduction
                                                                                                                  .SavingDeductionActions
                                                                                                                  .Where(x => x.RequestStatus == SavingDeductionActionStatus.Approved)
                                                                                                                  .OrderByDescending(x => x.SubmitionDate)
                                                                                                                  .FirstOrDefault()?.Request?.RequestOrder ?? savingDeduction.Request.RequestOrder : savingDeduction.Request.RequestOrder;

                savingDeductionDto.PendingRequestOrder = savingDeduction.SavingDeductionActions.Any() ? savingDeduction
                                                        .SavingDeductionActions
                                                        .Where(x => x.RequestStatus == SavingDeductionActionStatus.Pending)!
                                                        .FirstOrDefault()?.Request?.RequestOrder : savingDeduction.RequestStatus == Entities.Enum.StatusParent.Pending ? savingDeduction?.Request?.RequestOrder : null;

                if (await IsFreezedAsync(employeeId, SavingDeductionRequestType.Withdraw))
                    savingDeductionDto.WithDrawFreezingOnDate = GetFreezingAction(savingDeduction, SavingDeductionRequestType.Withdraw)?.WithdrawDeductionEndDate;
                if (await IsFreezedAsync(employeeId, SavingDeductionRequestType.TemporaryStop))
                {
                    var tempStopFreezing = GetFreezingAction(savingDeduction, SavingDeductionRequestType.TemporaryStop);
                    savingDeductionDto.TempStopFreezingEndDate = tempStopFreezing?.TemporaryStopDate.Value.AddMonths(tempStopFreezing.TemporaryStopMonthsNumber.Value);
                    savingDeductionDto.TempStopFreezingOnDate = tempStopFreezing?.TemporaryStopDate;

                }
                if (await IsFreezedAsync(employeeId, SavingDeductionRequestType.ContinueTheProgram))
                    savingDeductionDto.ContinueFreezingOnDate = GetFreezingAction(savingDeduction, SavingDeductionRequestType.ContinueTheProgram)?.EffectiveDate;
                if (await IsFreezedAsync(employeeId, SavingDeductionRequestType.UpdateTheRationPercentage))
                    savingDeductionDto.UpdateRatioFreezingOnDate = GetFreezingAction(savingDeduction, SavingDeductionRequestType.UpdateTheRationPercentage)?.EffectiveDate;
                if (await IsLockedAsync(employeeId))
                    savingDeductionDto.LockedUntilDate = savingDeduction.WithdrawDeductionEndDate?.AddMonths(3);
            }

            savingDeductionDto.SavingDeductionSubmitionStatus = await GetSavingDeductionSubmitionStatusAsync(employeeId);

            return savingDeductionDto;
        }

        private async Task<SavingDeductionSubmitionStatusDto> GetSavingDeductionSubmitionStatusAsync(string employeeId)
        {
            var savingDeductionSubmitionstatus = new SavingDeductionSubmitionStatusDto();

            if (await HasPendingSavingsAsync(employeeId))
                savingDeductionSubmitionstatus.SubmitStatus = (int)SavingSubmitStatus.PedingRequestLock;
            else if (await IsFreezedAsync(employeeId, SavingDeductionRequestType.TemporaryStop))
                savingDeductionSubmitionstatus.SubmitStatus = (int)SavingSubmitStatus.TempStopFreezingOn;
            else if (await IsFreezedAsync(employeeId, SavingDeductionRequestType.Withdraw))
                savingDeductionSubmitionstatus.SubmitStatus = (int)SavingSubmitStatus.WithDrawFreezingOn;
            else if (await IsFreezedAsync(employeeId, SavingDeductionRequestType.ContinueTheProgram))
                savingDeductionSubmitionstatus.SubmitStatus = (int)SavingSubmitStatus.ContinueFreezingOn;
            else if (await IsFreezedAsync(employeeId, SavingDeductionRequestType.UpdateTheRationPercentage))
                savingDeductionSubmitionstatus.SubmitStatus = (int)SavingSubmitStatus.UpdateRatioFreezingOn;
            else if (await IsLockedAsync(employeeId))
                savingDeductionSubmitionstatus.SubmitStatus = (int)SavingSubmitStatus.Locked;
            else if (await CanSubmitNewAsync(employeeId) && await IsLowRatingAsync(employeeId))
                savingDeductionSubmitionstatus.SubmitStatus = (int)SavingSubmitStatus.LowRating;
            else
                savingDeductionSubmitionstatus.SubmitStatus = (int)SavingSubmitStatus.CanSubmit;


            savingDeductionSubmitionstatus.TempStopSubmitStatus = (int)(await CanTempStopOrUpdatRatioAsync(employeeId, SavingDeductionRequestType.TemporaryStop)).status;
            savingDeductionSubmitionstatus.UpdateRatioSubmitStatus = (int)(await CanTempStopOrUpdatRatioAsync(employeeId, SavingDeductionRequestType.UpdateTheRationPercentage)).status;

            return savingDeductionSubmitionstatus;
        }

        private static SavingDeductionAction GetFreezingAction(SavingDeduction savingDeduction, SavingDeductionRequestType requestType)
        {
            return savingDeduction
                                  .SavingDeductionActions
                                  .Where(x => x.RequestStatus == SavingDeductionActionStatus.Approved && x.RequestType == requestType)
                                  .OrderByDescending(x => x.SubmitionDate)
                                  .FirstOrDefault();
        }

        public async Task<List<ProvisionServiceRq>> ProcessTempStopToWithDrawRequests()
        {

            LogWriter.LogWrite("ProcessTempStopRequests started", "ProcessTempStopRequests", "");

            var procItems = await _savingDeductionRepository.GetListOfStaleTempStop();
            //List<ProvisionServiceRq> bpmDtos = new List<ProvisionServiceRq>();
            foreach (var procItem in procItems)
            {
                try
                {
                    procItem.MasterRequestStatus = MasterRequestStatus.Withdraw;
                    procItem.WithdrawDeductionEndDate = procItem.TemporaryStopdeductionEndDate;
                    await _savingDeductionRepository.UpdateAsync(procItem);
                    await _uow.CommitAsync();
                    //ProvisionServiceRq dto = await PrepareAutoWithyDrawBpmRequestDto(procItem);
                    //bpmDtos.Add(dto);
                }
                catch (Exception ex)
                {
                    LogWriter.LogWrite(ex.Message, "ProcessTempStopRequests", "");
                    throw;
                }
            }
            return null;
            //return bpmDtos;
        }

        private async Task<ProvisionServiceRq> PrepareAutoWithyDrawBpmRequestDto(SavingDeduction procItem)
        {
            var p = new InitiateRequestPayload();
            Service service = await _serviceRepository.GetAsync(a => a.BusinessServiceName == Constants.SavingServiceName);
            string userEmail = await _requestRepository.Query().AsNoTracking().Where(x => x.RequestOrder == procItem.RequestOrder).Select(x => x.CreatedByEmail).FirstOrDefaultAsync();
            var createdForUserDetails = await _userCacheService.RestoreUserFromCache(userEmail, Language.En);
            var userProfileDetails = ManualMapperConfig.UserProfile(createdForUserDetails);
            var newitem = JToken.FromObject(PrepareSavingDeductionBPMDto(new SavingDeductionDto()
            {
                MasterRequestStatus = (int)MasterRequestStatus.TemporaryStop,
                EffectiveDate = procItem.EffectiveDate,
                RatioPercentage = procItem.RatioPercentage,
                LastEffectiveDate = procItem.LastEffectiveDate
            }, new SavingDeductionsFormDto()
            {
                WithdrawTerminationDate = procItem.TemporaryStopdeductionEndDate?.ToString(Constants.DateFormat),
                RequestOrder = procItem.SavingDeductionActions.OrderByDescending(x => x.CompletionDate).First().RequestOrder,
                EffectiveDate = procItem.EffectiveDate.ToString(Constants.DateFormat),
                RequestType = new ComboControl()
                {
                    key = ((int)SavingDeductionRequestType.Withdraw).ToString(),
                    text = SavingDeductionRequestType.Withdraw.ToString()
                },
                ReasonOfWithdraw = new ComboControl()
                {
                    key = "3",
                    text = "Withdraw"
                }
            }));
            var newlist = new List<InitiateRequestDto>();
            newlist.Add(new InitiateRequestDto() { id = "savingsDeductionsRequest", name = "savingsDeductionsRequest", label = "savingsDeductionsRequest", @type = "customComponent", value = new List<dynamic>() { newitem } });
            p.Payload = newlist.ToArray();

            var dto = _bpmRepository.PrepareInitiateBpmRequestDto(p, service, userProfileDetails, Language.En, procItem.SavingDeductionActions.OrderByDescending(x => x.CompletionDate).First().RequestOrder, false, userProfileDetails?.UserAD?.EmailAddress);
            return dto;
        }

        public async Task<bool> ProcessPendingTempstopRequests()
        {
            var savingDeductions = await _savingDeductionRepository.GetPendingTemporaryStopsAsync();
            savingDeductions?.ForEach(async savingDeduction =>
            {
                savingDeduction.MasterRequestStatus = MasterRequestStatus.TemporaryStop;
                savingDeduction.TemporaryStopDate = savingDeduction.SavingDeductionActions.First().TemporaryStopDate;
                savingDeduction.TemporaryStopdeductionEndDate = savingDeduction.SavingDeductionActions.First().TemporaryStopdeductionEndDate;
                savingDeduction.TemporaryStopMonthsNumber = savingDeduction.SavingDeductionActions.First().TemporaryStopMonthsNumber;
                savingDeduction.LastActionUpdateDate = DateTime.Now;
                savingDeduction.LastActionRequestId = savingDeduction.SavingDeductionActions.First().RequestId;
                await _savingDeductionRepository.UpdateAsync(savingDeduction);
            });
            return (await _uow.CommitAsync()) > 0;
        }

        public async Task<bool> ProcessPendingWithdrawRequests()
        {
            var savingDeductions = await _savingDeductionRepository.GetPendingWithdrawsAsync();
            savingDeductions?.ForEach(async savingDeduction =>
            {
                savingDeduction.WithdrawReason = savingDeduction.SavingDeductionActions.First().WithdrawReason;
                savingDeduction.WithdrawTerminationDate = savingDeduction.SavingDeductionActions.First().WithdrawTerminationDate;
                savingDeduction.WithdrawDeductionEndDate = savingDeduction.SavingDeductionActions.First().WithdrawDeductionEndDate;
                savingDeduction.MasterRequestStatus = MasterRequestStatus.Withdraw;
                savingDeduction.LastActionUpdateDate = DateTime.Now;
                savingDeduction.LastActionRequestId = savingDeduction.SavingDeductionActions.First().RequestId;
                await _savingDeductionRepository.UpdateAsync(savingDeduction);
            });
            return (await _uow.CommitAsync()) > 0;
        }
        public async Task<bool> ProcessPendingUpdateRatioRequests()
        {
            var savingDeductions = await _savingDeductionRepository.GetPendingUpdateRatioAsync();
            savingDeductions?.ForEach(async savingDeduction =>
            {
                savingDeduction.LastRatioPercentage = savingDeduction.SavingDeductionActions.First().RatioPercentage;
                savingDeduction.LastEffectiveDate = savingDeduction.SavingDeductionActions.First().EffectiveDate;
                savingDeduction.LastActionUpdateDate = DateTime.Now;
                savingDeduction.LastActionRequestId = savingDeduction.SavingDeductionActions.First().RequestId;
                await _savingDeductionRepository.UpdateAsync(savingDeduction);
            });
            return (await _uow.CommitAsync()) > 0;
        }

        public async Task<bool> ProcessPendingContinueProgramRequests()
        {
            var savingDeductions = await _savingDeductionRepository.GetPendingContinueProgramAsync();
            savingDeductions?.ForEach(async savingDeduction =>
            {
                savingDeduction.MasterRequestStatus = MasterRequestStatus.Active;
                savingDeduction.LastEffectiveDate = savingDeduction.SavingDeductionActions.First().EffectiveDate;
                savingDeduction.LastActionUpdateDate = DateTime.Now;
                savingDeduction.LastActionRequestId = savingDeduction.SavingDeductionActions.First().RequestId;
                await _savingDeductionRepository.UpdateAsync(savingDeduction);
            });
            return (await _uow.CommitAsync()) > 0;
        }
        public async Task<List<SavingDeduction>> GetPendingTempstopRequests()
        {
            return await _savingDeductionRepository.GetPendingTemporaryStopsAsync();
        }
        public async Task<SavingDeductionHistoryDto> GetPreviousAsync(string requestOrder)
        {

            SavingDeduction savingDeduction = null;
            var savingDeductionId = (await _savingDeductionActionsRepository
                .Query()
                .AsNoTracking()
                .Where(x => x.RequestOrder == requestOrder).FirstOrDefaultAsync())?.SavingDeductionId;
            if (savingDeductionId == null)
            {
                savingDeduction = await _savingDeductionRepository
                    .Query()
                    .AsNoTracking()
                    .Where(x => x.RequestOrder == requestOrder).FirstOrDefaultAsync();

                if (savingDeduction == null)
                    throw new Exception("Request order not found");
                else // in case of new request
                    return null;
            }
            else
            {
                savingDeduction = await _savingDeductionRepository
                                        .Query()
                                        .AsNoTracking()
                                        .Where(x => x.Id == savingDeductionId).FirstOrDefaultAsync();
            }

            SavingDeductionHistoryDto savingDeductionHistoryDto = new SavingDeductionHistoryDto()
            {
                ProgramJoiningDate = savingDeduction.EffectiveDate,
                InvestType = savingDeduction.InvestType
            };

            var savingDeductionActions = await _savingDeductionActionsRepository
                .Query()
                .AsNoTracking()
                .Where(x => x.SavingDeductionId == savingDeductionId
                && (x.RequestStatus == SavingDeductionActionStatus.Approved || x.RequestOrder == requestOrder))
                .ToListAsync();

            // if action count is less than 1, hence, this the first request over the new request 
            if (savingDeductionActions != null && savingDeductionActions.Count > 1)
            {
                int indexOfRequest = savingDeductionActions.FindIndex(x => x.RequestOrder == requestOrder);
                indexOfRequest--;
                // in case of continue the program there is no data to display

                if (indexOfRequest >= 0)
                {
                    SavingDeductionAction savingDeductionAction = savingDeductionActions[indexOfRequest];

                    switch (savingDeductionAction.RequestType)
                    {
                        case SavingDeductionRequestType.UpdateTheRationPercentage:
                        case SavingDeductionRequestType.ContinueTheProgram:
                            savingDeductionHistoryDto.RequestStatus = (int)MasterRequestStatus.Active;
                            break;
                        case SavingDeductionRequestType.TemporaryStop:
                            savingDeductionHistoryDto.RequestStatus = (int)MasterRequestStatus.TemporaryStop;
                            savingDeductionHistoryDto.TempStopDeductionEndDate = savingDeductionAction.TemporaryStopdeductionEndDate;
                            savingDeductionHistoryDto.TemporaryStopDate = savingDeductionAction.TemporaryStopDate;
                            savingDeductionHistoryDto.TemporaryStopMonthsNumber = savingDeductionAction.TemporaryStopMonthsNumber;
                            break;
                    }
                    savingDeductionHistoryDto.RatioPercentage = null;
                    savingDeductionHistoryDto.EffectiveDate = null;

                    for (int i = indexOfRequest; i >= 0; i--)
                    {
                        if (savingDeductionActions[i].RatioPercentage != null && savingDeductionHistoryDto.RatioPercentage == null)
                        {
                            savingDeductionHistoryDto.RatioPercentage = savingDeductionActions[i].RatioPercentage;
                        }
                        if (savingDeductionActions[i].EffectiveDate != null && savingDeductionHistoryDto.EffectiveDate == null)
                        {
                            savingDeductionHistoryDto.EffectiveDate = savingDeductionActions[i].EffectiveDate;
                        }
                    }
                    savingDeductionHistoryDto.RequestOrder = savingDeductionAction.RequestOrder;
                    savingDeductionHistoryDto.RequestDate = savingDeductionAction.CompletionDate.GetValueOrDefault();
                    savingDeductionHistoryDto.EffectiveDate ??= savingDeductionAction.EffectiveDate.HasValue ? savingDeductionAction.EffectiveDate.Value : savingDeduction.EffectiveDate;
                    savingDeductionHistoryDto.RatioPercentage ??= savingDeductionAction.RatioPercentage ?? savingDeduction.LastRatioPercentage;

                    return savingDeductionHistoryDto;
                }
            }

            //return master request it is new approved request
            savingDeductionHistoryDto.RequestOrder = savingDeduction.RequestOrder;
            savingDeductionHistoryDto.EffectiveDate = savingDeduction.EffectiveDate;
            savingDeductionHistoryDto.InvestType = savingDeduction.InvestType;
            savingDeductionHistoryDto.RequestDate = savingDeduction.CompletionDate.Value;
            savingDeductionHistoryDto.RequestStatus = (int)MasterRequestStatus.Active; // Active Request
            savingDeductionHistoryDto.RatioPercentage = savingDeduction.RatioPercentage;

            return savingDeductionHistoryDto;
        }

        public async Task<bool> ValidateFormDataAsync(SavingDeductionsFormDto savingDeductionFormDto)
        {
            var requestType = Enum.Parse<SavingDeductionRequestType>(savingDeductionFormDto.RequestType.key);
            int.TryParse(savingDeductionFormDto.RatioPercentage?.text?.Replace("%", ""), out int ratio);
            var masterSaving = await _savingDeductionRepository
                                .Query()
                                .AsNoTracking()
                                .Where(x => x.EmployeeId == savingDeductionFormDto.userId)
                                .OrderByDescending(x => x.SubmitionDate)
                                .LastOrDefaultAsync();

            if (masterSaving == null && requestType != SavingDeductionRequestType.New)
                throw new Exception("Invalid user id");

            switch (requestType)
            {
                case SavingDeductionRequestType.New:
                case SavingDeductionRequestType.UpdateTheRationPercentage:
                case SavingDeductionRequestType.ContinueTheProgram:
                    var effectiveDate = DateTime.ParseExact(savingDeductionFormDto.EffectiveDate, Constants.DateFormat, null);
                    if (effectiveDate.Date < DateTime.Now.Date || effectiveDate.Day != 1)
                        throw new ArgumentException("Invalid effective date");
                    if (requestType == SavingDeductionRequestType.New)
                    {
                        if (effectiveDate.Date != DateTime.ParseExact(savingDeductionFormDto.ProgramJoiningDate, Constants.DateFormat, null).Date)
                            throw new ArgumentException("Invalid program joining date");
                    }
                    break;
                case SavingDeductionRequestType.TemporaryStop:
                    if (DateTime.ParseExact(savingDeductionFormDto.TempStopDate, Constants.DateFormat, null).Date < DateTime.Now.Date)
                        throw new ArgumentException("Invalid Temp Stop Date");

                    if (int.TryParse(savingDeductionFormDto.TempStopMonthsNumber?.text, out int months) && (months > 3 || months < 1))
                        throw new ArgumentException("Invalid Temp Stop months");
                    break;
                case SavingDeductionRequestType.Withdraw:
                    var terminationDate = DateTime.ParseExact(savingDeductionFormDto.WithdrawTerminationDate, Constants.DateFormat, null).Date;
                    if (terminationDate < DateTime.Now.Date)
                        throw new ArgumentException("Invalid Withdraw Termination Date");

                    if (masterSaving.MasterRequestStatus == MasterRequestStatus.TemporaryStop)
                    {
                        if (terminationDate < masterSaving.TemporaryStopDate || terminationDate > masterSaving.TemporaryStopdeductionEndDate)
                        {
                            throw new ArgumentException("Invalid Withdraw Termination Date");
                        }
                    }
                    break;
                default:
                    break;
            }
            return true;
        }
        public async System.Threading.Tasks.Task RejectRequestAsync(SavingDeduction savingDeduction, SavingDeductionAction savingDeductionAction)
        {
            if (savingDeduction != null)
            {
                savingDeduction.RequestStatus = Entities.Enum.StatusParent.Rejected;
            }
            else if (savingDeductionAction != null)
            {
                savingDeductionAction.RequestStatus = SavingDeductionActionStatus.AutoRejected;
            }
            _uow.Commit();
        }
    }
}

