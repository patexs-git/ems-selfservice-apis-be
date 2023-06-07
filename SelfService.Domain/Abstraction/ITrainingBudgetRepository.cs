using Youxel.EntityFramework;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SelfService.Domain.DTO.Report;

namespace SelfService.Domain.Abstraction
{
    public interface ITrainingBudgetRepository : IRepository<TR_Budget>
    {
        Task<TR_Budget> GetEmployeeTrainingBudget(string userId);
        Task<List<TR_Budget>> GetAllTrainingBudget(TrainingBudgetRequestDto trainingBudgetRequestDto);
    }
}
