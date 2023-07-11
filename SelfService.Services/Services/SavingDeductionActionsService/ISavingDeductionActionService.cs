using SelfService.Entities.Entities;
using SelfService.Services.Services.SavingDeductionActionsService.Dto;
using SelfService.Services.Services.SavingDeductionService.Dto;
using System.Threading.Tasks;

namespace SelfService.Services.Services.SavingDeductionActionsService
{
    public interface ISavingDeductionActionService
    {
        Task<SavingDeductionAction> AddSavingDeductionActionAsync(SavingDeductionsFormDto savingDeductionsFormDto);
    }
}
