using Youxel.EntityFramework;
using SelfService.Entities.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SelfService.Domain.Abstraction
{
    public interface ISavingDeductionRepository : IRepository<SavingDeduction>
    {
        Task<List<SavingDeduction>> GetListOfStaleTempStop();
        Task<List<SavingDeduction>> GetPendingTemporaryStopsAsync();
        Task<List<SavingDeduction>> GetPendingWithdrawsAsync();
        Task<List<SavingDeduction>> GetPendingUpdateRatioAsync();
        Task<List<SavingDeduction>> GetPendingContinueProgramAsync();
        void UpdateSavingDeduction(SavingDeduction entity);
    }
}
