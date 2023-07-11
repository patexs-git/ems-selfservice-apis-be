using Youxel.EntityFramework;
using SelfService.Entities.Entities;
using ServiceStack.Script;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SelfService.Domain.Abstraction
{
    public interface ISavingDeductionActionsRepository:IRepository<SavingDeductionAction>
    {
        void UpdateSavingDeductionAction(SavingDeductionAction entity);
    }
}
