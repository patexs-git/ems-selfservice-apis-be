using SelfService.Domain.DTO;
using SelfService.Entities.Entities;
using SelfService.Entities.Enum;
using SelfService.Integration.Repositories.BpmRepository.Dtos.InitiateRequest;
using SelfService.Integration.Repositories.UserRepository.Dtos;
using SelfService.Services.Services.SavingDeductionService.Dto;
using SelfService.Services.Services.TrainingBudgetService.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.SavingDeductionService
{

    public interface ISavingDeductionService
    {
        Task<SavingDeductionResponseDto> AddSavingDeductionAsync(SavingDeductionsFormDto savingDeductionFormDto, EmployeeInfoDto employee);
        Task<bool> CanSavingDeductionAsync(string employeeId, SavingDeductionRequestType requestType, string WithdrawTerminationDate = null);
        Task<bool> UpdateSavingDeductionDecision(UpdateSavingDeductionsDecision updateEmployeeReques);
        SavingDecutionRequestbpmDto PrepareSavingDeductionBPMDto(SavingDeductionDto savingDeductionDto, SavingDeductionsFormDto savingDeductionFormDto);
        SavingDeductionsFormDto PrepareSavingDeductionDto(InitiateRequestDto[] payload);
        Task<SavingDeductionDto> GetAsync(string employeeId);
        Task<bool> IsValidLookups(SavingDeductionsFormDto savingDeductionFormDto, Language lang);
        Task<List<ProvisionServiceRq>> ProcessTempStopToWithDrawRequests();
        Task<bool> ProcessPendingTempstopRequests();
        Task<bool> ProcessPendingWithdrawRequests();
        Task<bool> ProcessPendingUpdateRatioRequests();
        Task<bool> ProcessPendingContinueProgramRequests();
        Task<List<SavingDeduction>> GetPendingTempstopRequests();
        Task<SavingDeductionHistoryDto> GetPreviousAsync(string requestOrder);
        Task<bool> ValidateFormDataAsync(SavingDeductionsFormDto savingDeductionFormDto);
        public System.Threading.Tasks.Task RejectRequestAsync(SavingDeduction savingDeduction,SavingDeductionAction savingDeductionAction);

    }
}
